using System.Runtime.CompilerServices;
using KadenaFiesta.Data;
using KadenaFiesta.Domain;
using KadenaFiesta.Structures;

namespace KadenaFiesta.Tests;

public sealed class OriginalDecksTests : IDisposable
{
    private readonly TestDb _t = new();
    public void Dispose() => _t.Dispose();

    private static (string, string, string, string?, string?)[] Content(SlideList list) =>
        list.TraverseForward().Select(s => (s.Title, s.BodyText, s.Layout, s.ImagePath, s.ImageCredit)).ToArray();

    private static (string, string, string, string?, string?)[] Content(IEnumerable<Slide> slides) =>
        slides.Select(s => (s.Title, s.BodyText, s.Layout, s.ImagePath, s.ImageCredit)).ToArray();

    private static long Count(TestDb t, string sql, params (string, object?)[] args)
    {
        using var conn = t.Db.Open();
        return KadenaDb.Scalar<long>(conn, null, sql, args);
    }

    private static string RepoRoot([CallerFilePath] string file = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!, "..", ".."));

    [Fact]
    public void Research_covers_all_42_topics_with_overview_highlights_and_sources()
    {
        Assert.Equal(42, FestivalData.All.Length);
        Assert.Equal(Seed.Topics.Select(t => t.Name).OrderBy(n => n), FestivalData.All.Select(f => f.Name).OrderBy(n => n));
        foreach (var f in FestivalData.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(f.Overview), f.Name);
            Assert.NotEmpty(f.History);
            Assert.NotEmpty(f.Highlights);
            Assert.NotEmpty(f.Practical);
            Assert.NotEmpty(f.Sources);
            Assert.All(f.Sources, s => Assert.StartsWith("https://", s.Url));
            Assert.Contains(f.Confidence, new[] { "high", "medium", "low" });
            if (f.Status == FestivalResearch.Limited) Assert.False(string.IsNullOrWhiteSpace(f.StatusNote), f.Name);
        }

        _t.NewService();
        Assert.Equal(0, Count(_t, "SELECT COUNT(*) FROM topics WHERE overview = '' OR research_status = '' OR research_version <> $v", ("$v", FestivalData.Version)));
        Assert.Equal(FestivalData.All.Sum(f => f.Sources.Length), Count(_t, "SELECT COUNT(*) FROM topic_sources"));
        Assert.Equal(0, Count(_t, "SELECT COUNT(*) FROM topics t WHERE NOT EXISTS (SELECT 1 FROM topic_sources s WHERE s.topic_id = t.topic_id)"));
    }

    [Fact]
    public void Every_bundled_photo_has_a_credit_and_every_credit_has_a_file()
    {
        var dir = Path.Combine(RepoRoot(), "src", "KadenaFiesta", "wwwroot", "img", "festivals");
        var files = Directory.Exists(dir) ? Directory.GetFiles(dir).Select(Path.GetFileName).OrderBy(n => n).ToArray() : Array.Empty<string?>();
        var photos = FestivalData.All.SelectMany(f => f.Photos).ToArray();
        Assert.Equal(photos.Select(p => p.File).OrderBy(n => n), files);
        foreach (var p in photos)
        {
            Assert.False(string.IsNullOrWhiteSpace(p.Author), p.File);
            Assert.False(string.IsNullOrWhiteSpace(p.License), p.File);
            Assert.False(string.IsNullOrWhiteSpace(p.Caption), p.File);
            Assert.StartsWith("https://commons.wikimedia.org/wiki/File:", p.FilePage);
            Assert.StartsWith("http", p.LicenseUrl);
            Assert.Equal($"Photo: {p.Author}, {p.License} via Wikimedia Commons", p.Credit);
            Assert.True(new FileInfo(Path.Combine(dir, p.File)).Length >= 5 * 1024, p.File);
        }

        var svc = _t.NewService();
        Assert.Equal(photos.Length, svc.Photos.Length);
        Assert.Equal(photos.Select(p => p.Path).OrderBy(x => x), svc.Photos.Select(p => p.Path).OrderBy(x => x));
    }

    [Fact]
    public void Fresh_database_has_a_researched_original_for_every_topic()
    {
        var svc = _t.NewService();
        Assert.Equal(42, Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'ORIGINAL' AND seed_version = $v", ("$v", FestivalData.Version)));
        foreach (var topic in svc.Topics)
        {
            var research = FestivalDecks.Find(topic.Name)!;
            var deck = svc.GetOriginal(topic.Id)!;
            ListAssert.Integrity(deck.Slides);
            var slides = deck.Slides.TraverseForward();
            Assert.InRange(slides.Length, 7, 11);
            Assert.Equal(research.DeckNote, deck.Info.SourceNote);
            Assert.Equal(SlideLayouts.Title, slides[0].Layout);
            Assert.Equal(topic.Name, slides[0].Title);
            Assert.Equal($"{topic.Location} · {topic.DateText}", slides[0].BodyText);
            Assert.Equal(new[] { "Overview", "History" }, slides.Skip(1).Take(2).Select(s => s.Title));
            Assert.Contains(slides, s => s.Title == "Highlights");
            Assert.Contains(slides, s => s.Title == "Why it is celebrated");
            Assert.Contains(slides, s => s.Title == "When and where");
            var sources = slides[^1];
            Assert.Equal("Sources", sources.Title);
            Assert.Contains(FestivalResearch.ConfirmLine, sources.BodyText);
            Assert.Contains("Status: " + research.Status, sources.BodyText);
            foreach (var s in research.Sources) Assert.Contains($"{s.Publisher}: {s.Title}", sources.BodyText);
            if (research.SourceNote.Length > 0) Assert.Contains("Source note: " + research.SourceNote, sources.BodyText);
            Assert.Equal(research.Photos.Length, slides.Count(s => s.Layout == SlideLayouts.Image));
            if (research.Photos.Length > 0)
            {
                Assert.Equal(research.Photos[0].Path, slides[0].ImagePath);
                Assert.Equal(research.Photos[0].Credit, slides[0].ImageCredit);
            }
            else Assert.Null(slides[0].ImagePath);
            foreach (var s in slides)
            {
                Assert.DoesNotContain(((char)0x2014).ToString(), s.Title + s.BodyText + s.ImageCredit);
                Assert.True(s.ImagePath == null || s.ImageCredit != null, s.Title);
                Assert.True(s.Title.Length <= Services.PresentationService.MaxTitle && s.BodyText.Length <= Services.PresentationService.MaxBody);
            }
        }
    }

    [Fact]
    public void Photo_credit_travels_with_the_revised_copy_and_survives_saving()
    {
        var svc = _t.NewService();
        var topic = svc.Topics.First(t => FestivalDecks.Find(t.Name)!.Photos.Length > 0);
        var user = _t.ActorFor("user");
        var copy = svc.CopyOriginal(topic.Id);
        var original = Content(svc.GetOriginal(topic.Id)!.Slides);
        Assert.Equal(original, Content(copy));
        var info = svc.SaveRevision(user, topic.Id, copy, svc.GetOriginal(topic.Id)!.Info.Id);
        var saved = svc.LoadPresentation(info.Id)!;
        Assert.Equal(original, Content(saved.Slides));
        Assert.Contains(saved.Slides.TraverseForward(), s => s.ImageCredit != null && s.ImageCredit.EndsWith("via Wikimedia Commons"));
    }

    [Fact]
    public void Upgrade_replaces_untouched_legacy_originals_and_keeps_edited_originals_and_revisions()
    {
        var user = _t.ActorFor("user");
        LegacyDatabase.Downgrade(_t);
        string edited = "Moriones", revisedTopic = "Sinulog", missing = "Kadayawan";
        _t.RemoveOriginal(missing);
        long moriones, sinulog, revisionId;
        using (var conn = _t.Db.Open())
        {
            moriones = KadenaDb.Scalar<long>(conn, null, "SELECT presentation_id FROM presentations p JOIN topics t ON t.topic_id = p.topic_id WHERE t.name = $n AND version_type = 'ORIGINAL'", ("$n", edited));
            KadenaDb.Exec(conn, null, "UPDATE slides SET title = 'Masks and costumes' WHERE presentation_id = $p AND position = 2", ("$p", moriones));
            sinulog = KadenaDb.Scalar<long>(conn, null, "SELECT presentation_id FROM presentations p JOIN topics t ON t.topic_id = p.topic_id WHERE t.name = $n AND version_type = 'ORIGINAL'", ("$n", revisedTopic));
            revisionId = LegacyDatabase.InsertRevision(conn, sinulog, user.UserId);
        }
        string LegacySnapshot(long id) { using var c = _t.Db.Open(); return LegacyDatabase.Slides(c, id); }
        string morionesBefore = LegacySnapshot(moriones);
        string revisionBefore = LegacySnapshot(revisionId);

        _t.Db.EnsureCreated(new SeedAccounts());

        var svc = _t.NewService();
        Assert.Equal(42, Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'ORIGINAL'"));
        Assert.Equal(1, Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'REVISED'"));
        foreach (var topic in svc.Topics)
        {
            var deck = svc.GetOriginal(topic.Id)!;
            ListAssert.Integrity(deck.Slides);
            if (topic.Name == edited)
            {
                Assert.Equal(moriones, deck.Info.Id);
                Assert.Equal(Seed.PendingVerification, deck.Info.SourceNote);
                Assert.Equal("Masks and costumes", deck.Slides.Head!.Next!.Data.Title);
                continue;
            }
            Assert.Equal(Content(FestivalDecks.Build(FestivalDecks.Find(topic.Name)!, topic.Location, topic.DateText)), Content(deck.Slides));
        }
        Assert.Equal(sinulog, svc.GetOriginal(svc.Topics.Single(t => t.Name == revisedTopic).Id)!.Info.Id);
        Assert.Equal(morionesBefore, LegacySnapshot(moriones));
        Assert.Equal(revisionBefore, LegacySnapshot(revisionId));
        Assert.Equal((int?)sinulog, svc.LoadPresentation((int)revisionId)!.Info.BasedOnPresentationId);

        string snapshot = Snapshot();
        _t.Db.EnsureCreated(new SeedAccounts());
        _t.Db.EnsureCreated(new SeedAccounts());
        Assert.Equal(snapshot, Snapshot());
    }

    [Fact]
    public void Admin_edits_mark_the_original_as_edited_so_the_upgrade_leaves_it_alone()
    {
        var svc = _t.NewService();
        var admin = _t.ActorFor("admin");
        var topic = svc.Topics.Single(t => t.Name == "Pahiyas");
        svc.EditOriginalSlide(admin, topic.Id, 1, new Slide { Title = "Admin overview", BodyText = "- Edited by the admin" });
        Assert.Equal(1, Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'ORIGINAL' AND seed_version IS NULL"));
        var before = Snapshot();
        _t.Db.EnsureCreated(new SeedAccounts());
        Assert.Equal(before, Snapshot());
        Assert.Equal("Admin overview", _t.NewService().GetOriginal(topic.Id)!.Slides.Head!.Next!.Data.Title);
    }

    [Fact]
    public void Upgrade_is_idempotent_on_a_fresh_database()
    {
        string snapshot = Snapshot();
        _t.Db.EnsureCreated(new SeedAccounts());
        _t.Db.EnsureCreated(new SeedAccounts());
        Assert.Equal(snapshot, Snapshot());
    }

    private string Snapshot()
    {
        using var conn = _t.Db.Open();
        var sb = new System.Text.StringBuilder();
        foreach (var sql in new[]
        {
            "SELECT p.presentation_id, p.topic_id, p.version_type, p.title, p.saved_at, p.source_note, p.seed_version, s.slide_id, s.position, s.prev_slide_id, s.next_slide_id, s.title, s.body_text, s.image_path, s.image_credit, s.updated_at FROM presentations p LEFT JOIN slides s ON s.presentation_id = p.presentation_id ORDER BY p.presentation_id, s.position",
            "SELECT topic_id, overview, research_status, status_note, source_note, research_version, updated_at FROM topics ORDER BY topic_id",
            "SELECT * FROM topic_sources ORDER BY source_id",
            "SELECT * FROM topic_photos ORDER BY photo_id",
        })
        {
            using var cmd = KadenaDb.Command(conn, null, sql);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                for (int i = 0; i < r.FieldCount; i++) sb.Append(r.IsDBNull(i) ? "~" : r.GetValue(i)).Append('|');
        }
        return sb.ToString();
    }
}

public static class LegacyDatabase
{
    public static void Downgrade(TestDb t)
    {
        t.InstallLegacyDecks();
        using var conn = t.Db.Open();
        using var tx = conn.BeginTransaction();
        KadenaDb.Exec(conn, tx, "DROP TABLE topic_sources; DROP TABLE topic_photos;");
        foreach (var (table, column) in new[]
        {
            ("topics", "overview"), ("topics", "research_status"), ("topics", "status_note"), ("topics", "source_note"), ("topics", "research_version"),
            ("presentations", "seed_version"), ("slides", "image_credit"),
        })
            KadenaDb.Exec(conn, tx, $"ALTER TABLE {table} DROP COLUMN {column}");
        tx.Commit();
    }

    public static long InsertRevision(Microsoft.Data.Sqlite.SqliteConnection conn, long basedOn, int userId)
    {
        long topicId = KadenaDb.Scalar<long>(conn, null, "SELECT topic_id FROM presentations WHERE presentation_id = $p", ("$p", basedOn));
        long id = KadenaDb.Scalar<long>(conn, null,
            """
            INSERT INTO presentations (topic_id, version_type, version_no, title, saved_by, saved_at, based_on_presentation_id, source_note, created_at, updated_at)
            VALUES ($t, 'REVISED', 1, 'Mine', $u, '2026-11-02 09:00:00', $b, '', '2026-11-02 09:00:00', '2026-11-02 09:00:00'); SELECT last_insert_rowid();
            """, ("$t", topicId), ("$u", userId), ("$b", basedOn));
        long first = KadenaDb.Scalar<long>(conn, null,
            "INSERT INTO slides (presentation_id, position, title, body_text, layout, created_at, updated_at) VALUES ($p, 1, 'My title', 'Mine', 'title', 'x', 'x'); SELECT last_insert_rowid();", ("$p", id));
        long second = KadenaDb.Scalar<long>(conn, null,
            "INSERT INTO slides (presentation_id, position, prev_slide_id, title, body_text, layout, created_at, updated_at) VALUES ($p, 2, $prev, 'Where and when', '- Old seeded text', 'bullets', 'x', 'x'); SELECT last_insert_rowid();",
            ("$p", id), ("$prev", first));
        KadenaDb.Exec(conn, null, "UPDATE slides SET next_slide_id = $n WHERE slide_id = $id", ("$n", second), ("$id", first));
        return id;
    }

    public static string Slides(Microsoft.Data.Sqlite.SqliteConnection conn, long presentationId)
    {
        using var cmd = KadenaDb.Command(conn, null,
            "SELECT slide_id, position, prev_slide_id, next_slide_id, title, body_text, layout, image_path, updated_at FROM slides WHERE presentation_id = $p ORDER BY position", ("$p", presentationId));
        using var r = cmd.ExecuteReader();
        var sb = new System.Text.StringBuilder();
        while (r.Read())
            for (int i = 0; i < r.FieldCount; i++) sb.Append(r.IsDBNull(i) ? "~" : r.GetValue(i)).Append('|');
        return sb.ToString();
    }
}
