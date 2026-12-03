using System.Globalization;
using KadenaFiesta.Data;
using KadenaFiesta.Domain;
using KadenaFiesta.Structures;
using Microsoft.Data.Sqlite;

namespace KadenaFiesta.Services;

public sealed class KadenaException : Exception
{
    public KadenaException(string message) : base(message) { }
}

public sealed class RoleException : Exception
{
    public RoleException(string message) : base(message) { }
}

public sealed record Actor(int UserId, string Username, string Role)
{
    public bool IsAdmin => Role == Roles.Admin;
}

public sealed class Deck
{
    public required PresentationInfo Info { get; init; }
    public required SlideList Slides { get; init; }
}

public sealed partial class PresentationService
{
    public const int MaxSlides = 60;
    public const int MaxTitle = 120;
    public const int MaxBody = 2000;
    public const int MaxCredit = 300;

    private readonly KadenaDb _db;
    private readonly Func<DateTime> _clock;
    private readonly object _sync = new();
    private Category[] _categories = Array.Empty<Category>();
    private Topic[] _topics = Array.Empty<Topic>();
    private readonly Dictionary<int, Deck> _originals = new();
    private TopicPhoto[] _photos = Array.Empty<TopicPhoto>();

    public PresentationService(KadenaDb db, Func<DateTime>? clock = null)
    {
        _db = db;
        _clock = clock ?? (() => DateTime.Now);
        Load();
    }

    private string Stamp() => _clock().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    public Category[] Categories => _categories;
    public Topic[] Topics => _topics;

    public Topic? FindTopic(int id)
    {
        foreach (var t in _topics) if (t.Id == id) return t;
        return null;
    }

    public TopicPhoto[] Photos => _photos;

    public TopicPhoto[] PhotosFor(int topicId) => _photos.Where(p => p.TopicId == topicId).ToArray();

    public Topic[] TopicsIn(int categoryId) => _topics.Where(t => t.CategoryId == categoryId).ToArray();

    public void Load()
    {
        lock (_sync)
        {
            using var conn = _db.Open();
            var cats = new List<Category>();
            using (var cmd = KadenaDb.Command(conn, null, "SELECT category_id, name, icon, sort_order FROM categories ORDER BY sort_order"))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) cats.Add(new Category { Id = r.GetInt32(0), Name = r.GetString(1), Icon = r.GetString(2), SortOrder = r.GetInt32(3) });

            var topics = new List<Topic>();
            using (var cmd = KadenaDb.Command(conn, null,
                """
                SELECT t.topic_id, t.category_id, c.name, t.name, t.location, t.region, t.month, t.date_text
                FROM topics t JOIN categories c ON c.category_id = t.category_id
                ORDER BY c.sort_order, t.sort_order
                """))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    topics.Add(new Topic
                    {
                        Id = r.GetInt32(0), CategoryId = r.GetInt32(1), CategoryName = r.GetString(2), Name = r.GetString(3),
                        Location = r.GetString(4), Region = r.GetString(5), Month = r.GetString(6), DateText = r.GetString(7),
                    });

            var photos = new List<TopicPhoto>();
            using (var cmd = KadenaDb.Command(conn, null,
                """
                SELECT p.topic_id, p.position, p.file_path, p.author, p.license, p.license_url, p.file_page, p.caption
                FROM topic_photos p JOIN topics t ON t.topic_id = p.topic_id JOIN categories c ON c.category_id = t.category_id
                ORDER BY c.sort_order, t.sort_order, p.position
                """))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    photos.Add(new TopicPhoto
                    {
                        TopicId = r.GetInt32(0), Position = r.GetInt32(1), Path = r.GetString(2), Author = r.GetString(3), License = r.GetString(4),
                        LicenseUrl = r.GetString(5), FilePage = r.GetString(6), Caption = r.GetString(7),
                    });

            _originals.Clear();
            foreach (var info in QueryInfos(conn, null, "p.version_type = 'ORIGINAL'"))
                _originals[info.TopicId] = new Deck { Info = info, Slides = SlideStore.Read(conn, null, info.Id) };

            _categories = cats.ToArray();
            _topics = topics.ToArray();
            _photos = photos.ToArray();
        }
    }

    public Deck? GetOriginal(int topicId)
    {
        lock (_sync) return _originals.TryGetValue(topicId, out var d) ? d : null;
    }

    public bool HasOriginal(int topicId)
    {
        lock (_sync) return _originals.ContainsKey(topicId);
    }

    public SlideList CopyOriginal(int topicId)
    {
        lock (_sync)
        {
            if (!_originals.TryGetValue(topicId, out var deck))
                throw new KadenaException("The admin has not created the original yet, so there is nothing to copy.");
            return deck.Slides.DeepCopy();
        }
    }

    public Deck? LoadPresentation(int presentationId)
    {
        using var conn = _db.Open();
        var info = QueryInfos(conn, null, "p.presentation_id = $id", ("$id", presentationId)).FirstOrDefault();
        if (info == null) return null;
        return new Deck { Info = info, Slides = SlideStore.Read(conn, null, info.Id) };
    }

    public PresentationInfo[] RevisionsFor(int topicId, int userId)
    {
        using var conn = _db.Open();
        return QueryInfos(conn, null, "p.version_type = 'REVISED' AND p.topic_id = $t AND p.saved_by = $u ORDER BY p.version_no DESC",
            ("$t", topicId), ("$u", userId));
    }

    public PresentationInfo[] RevisionsBy(int userId)
    {
        using var conn = _db.Open();
        return QueryInfos(conn, null, "p.version_type = 'REVISED' AND p.saved_by = $u ORDER BY p.saved_at DESC, p.presentation_id DESC", ("$u", userId));
    }

    public int RevisionCount()
    {
        using var conn = _db.Open();
        return (int)KadenaDb.Scalar<long>(conn, null, "SELECT COUNT(*) FROM presentations WHERE version_type = 'REVISED'");
    }

    public PresentationInfo SaveRevision(Actor actor, int topicId, SlideList list, int? basedOnPresentationId)
    {
        var topic = FindTopic(topicId) ?? throw new KadenaException("That topic does not exist.");
        ValidateDeck(list);
        var snapshot = list.DeepCopy();
        lock (_sync)
        {
            var now = Stamp();
            using var conn = _db.Open();
            using var tx = conn.BeginTransaction();
            if (basedOnPresentationId != null
                && KadenaDb.Scalar<long>(conn, tx, "SELECT COUNT(*) FROM presentations WHERE presentation_id = $id AND topic_id = $t",
                    ("$id", basedOnPresentationId), ("$t", topicId)) == 0)
                basedOnPresentationId = _originals.TryGetValue(topicId, out var o) ? o.Info.Id : null;
            int versionNo = (int)KadenaDb.Scalar<long>(conn, tx,
                "SELECT COALESCE(MAX(version_no), 0) + 1 FROM presentations WHERE version_type = 'REVISED' AND topic_id = $t AND saved_by = $u",
                ("$t", topicId), ("$u", actor.UserId));
            long id = KadenaDb.Scalar<long>(conn, tx,
                """
                INSERT INTO presentations (topic_id, version_type, version_no, title, saved_by, saved_at, based_on_presentation_id, source_note, created_at, updated_at)
                VALUES ($t, 'REVISED', $v, $title, $u, $now, $based, '', $now, $now); SELECT last_insert_rowid();
                """,
                ("$t", topicId), ("$v", versionNo), ("$title", $"{topic.Name} · Revised v{versionNo}"), ("$u", actor.UserId), ("$now", now),
                ("$based", basedOnPresentationId));
            SlideStore.Write(conn, tx, id, snapshot, now);
            tx.Commit();
            return QueryInfos(conn, null, "p.presentation_id = $id", ("$id", id)).Single();
        }
    }

    public static void ValidateSlide(Slide s)
    {
        if (string.IsNullOrWhiteSpace(s.Title)) throw new KadenaException("Every slide needs a title.");
        if (s.Title.Trim().Length > MaxTitle) throw new KadenaException($"Slide titles can be at most {MaxTitle} characters.");
        if ((s.BodyText ?? "").Length > MaxBody) throw new KadenaException($"Slide text can be at most {MaxBody} characters.");
        if ((s.ImageCredit ?? "").Length > MaxCredit) throw new KadenaException($"Picture credits can be at most {MaxCredit} characters.");
        if (Array.IndexOf(SlideLayouts.All, s.Layout) < 0) throw new KadenaException("Please choose a valid slide layout.");
        if (!string.IsNullOrEmpty(s.ImagePath) && !s.ImagePath.StartsWith("/uploads/", StringComparison.Ordinal) && !s.ImagePath.StartsWith("/img/", StringComparison.Ordinal))
            throw new KadenaException("Slide pictures must be uploaded through Kadena Fiesta.");
    }

    public static void ValidateDeck(SlideList list)
    {
        if (list.Count == 0) throw new KadenaException("A presentation needs at least one slide before it can be saved.");
        if (list.Count > MaxSlides) throw new KadenaException($"A presentation can hold at most {MaxSlides} slides.");
        var problem = list.FindIntegrityProblem();
        if (problem != null) throw new InvalidOperationException("Slide chain is broken: " + problem);
        for (var n = list.Head; n != null; n = n.Next) ValidateSlide(n.Data);
    }

    private static PresentationInfo[] QueryInfos(SqliteConnection conn, SqliteTransaction? tx, string where, params (string, object?)[] args)
    {
        var result = new List<PresentationInfo>();
        using var cmd = KadenaDb.Command(conn, tx,
            $"""
            SELECT p.presentation_id, p.topic_id, p.version_type, p.version_no, p.title, p.saved_by, u.username, p.saved_at,
                   p.based_on_presentation_id, p.source_note, (SELECT COUNT(*) FROM slides s WHERE s.presentation_id = p.presentation_id)
            FROM presentations p JOIN users u ON u.user_id = p.saved_by
            WHERE {where}
            """, args);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            result.Add(new PresentationInfo
            {
                Id = r.GetInt32(0), TopicId = r.GetInt32(1), VersionType = r.GetString(2), VersionNo = r.GetInt32(3), Title = r.GetString(4),
                SavedBy = r.GetInt32(5), SavedByName = r.GetString(6),
                SavedAt = DateTime.ParseExact(r.GetString(7), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                BasedOnPresentationId = r.IsDBNull(8) ? null : r.GetInt32(8), SourceNote = r.GetString(9), SlideCount = r.GetInt32(10),
            });
        return result.ToArray();
    }
}
