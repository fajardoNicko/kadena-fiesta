using KadenaFiesta.Data;
using KadenaFiesta.Domain;
using KadenaFiesta.Structures;

namespace KadenaFiesta.Tests;

public sealed class OriginalDecksTests : IDisposable
{
    private static readonly string[] Handwritten = { "Giant Lantern Festival", "Simbang Gabi", "Sinulog", "Pahiyas" };
    private readonly TestDb _t = new();
    public void Dispose() => _t.Dispose();

    private static (string, string, string)[] Content(SlideList list) =>
        list.TraverseForward().Select(s => (s.Title, s.BodyText, s.Layout)).ToArray();

    private void DropGeneratedOriginals()
    {
        foreach (var name in Seed.Topics.Select(t => t.Name).Except(Handwritten)) _t.RemoveOriginal(name);
    }

    private static long Count(TestDb t, string sql)
    {
        using var conn = t.Db.Open();
        return KadenaDb.Scalar<long>(conn, null, sql);
    }

    [Fact]
    public void Fresh_database_has_an_original_for_every_topic_as_a_valid_linked_list()
    {
        var svc = _t.NewService();
        Assert.Equal(42, svc.Topics.Length);
        Assert.Equal(42, Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'ORIGINAL'"));
        foreach (var topic in svc.Topics)
        {
            var deck = svc.GetOriginal(topic.Id);
            Assert.NotNull(deck);
            ListAssert.Integrity(deck!.Slides);
            Assert.True(deck.Slides.Count >= 3, topic.Name);
            Assert.Equal(SlideLayouts.Title, deck.Slides.Head!.Data.Layout);
            Assert.Equal(Seed.PendingVerification, deck.Info.SourceNote);
            Assert.Equal(1, deck.Info.VersionNo);
        }
    }

    [Fact]
    public void Generated_decks_use_the_topic_fields_and_end_with_sources()
    {
        var svc = _t.NewService();
        var topic = svc.Topics.Single(t => t.Name == "Kadayawan");
        var slides = svc.GetOriginal(topic.Id)!.Slides.TraverseForward().ToArray();
        Assert.Equal("Kadayawan", slides[0].Title);
        Assert.Equal($"{topic.Location} · {topic.DateText}", slides[0].BodyText);
        Assert.Equal("Where and when", slides[1].Title);
        Assert.Equal("Sources", slides[^1].Title);
        Assert.Contains("ncca.gov.ph", slides[^1].BodyText);
        Assert.DoesNotContain("incomplete", slides[^1].BodyText);

        var incomplete = svc.GetOriginal(svc.Topics.Single(t => t.Name == "Hinugyaw").Id)!.Slides.TraverseForward().ToArray();
        Assert.Contains("Some details are still incomplete", incomplete[^1].BodyText);
    }

    [Fact]
    public void Every_deck_name_matches_a_topic()
    {
        var names = Seed.Topics.Select(t => t.Name).ToHashSet();
        Assert.All(OriginalDecks.All, d => Assert.Contains(d.Topic, names));
        Assert.Equal(38, OriginalDecks.All.Length);
        Assert.Equal(42, OriginalDecks.All.Select(d => d.Topic).Concat(Seed.Originals.Select(o => o.Topic)).Distinct().Count());
    }

    [Fact]
    public void Upgrade_adds_missing_originals_and_leaves_existing_originals_and_revisions_untouched()
    {
        DropGeneratedOriginals();
        var before = _t.NewService();
        Assert.Equal(4, Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'ORIGINAL'"));
        var user = _t.ActorFor("user");
        var sinulog = before.Topics.Single(t => t.Name == "Sinulog");
        var originalContent = Content(before.GetOriginal(sinulog.Id)!.Slides);
        var originalId = before.GetOriginal(sinulog.Id)!.Info.Id;
        var revised = before.CopyOriginal(sinulog.Id);
        revised.AddLast(new Slide { Title = "Mine", BodyText = "- extra" });
        before.SaveRevision(user, sinulog.Id, revised, originalId);
        long slidesBefore = Count(_t, $"SELECT COUNT(*) FROM slides WHERE presentation_id = {originalId}");
        long revisedBefore = Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'REVISED'");

        _t.Db.EnsureCreated(new SeedAccounts());

        var after = _t.NewService();
        Assert.Equal(42, Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'ORIGINAL'"));
        Assert.Equal(originalId, after.GetOriginal(sinulog.Id)!.Info.Id);
        Assert.Equal(originalContent, Content(after.GetOriginal(sinulog.Id)!.Slides));
        Assert.Equal(slidesBefore, Count(_t, $"SELECT COUNT(*) FROM slides WHERE presentation_id = {originalId}"));
        Assert.Equal(revisedBefore, Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'REVISED'"));
        Assert.Single(after.RevisionsFor(sinulog.Id, user.UserId));
        var adminId = _t.ActorFor("admin").UserId;
        foreach (var topic in after.Topics)
        {
            var deck = after.GetOriginal(topic.Id)!;
            ListAssert.Integrity(deck.Slides);
            Assert.Equal(adminId, deck.Info.SavedBy);
        }
    }

    [Fact]
    public void Upgrade_is_idempotent()
    {
        DropGeneratedOriginals();
        _t.Db.EnsureCreated(new SeedAccounts());
        string snapshot = Snapshot();
        _t.Db.EnsureCreated(new SeedAccounts());
        _t.Db.EnsureCreated(new SeedAccounts());
        Assert.Equal(snapshot, Snapshot());
        Assert.Equal(42, Count(_t, "SELECT COUNT(*) FROM presentations WHERE version_type = 'ORIGINAL'"));
    }

    private string Snapshot()
    {
        using var conn = _t.Db.Open();
        using var cmd = KadenaDb.Command(conn, null,
            "SELECT p.presentation_id, p.topic_id, p.version_type, s.slide_id, s.position, s.prev_slide_id, s.next_slide_id, s.title, s.body_text FROM presentations p LEFT JOIN slides s ON s.presentation_id = p.presentation_id ORDER BY p.presentation_id, s.position");
        using var r = cmd.ExecuteReader();
        var sb = new System.Text.StringBuilder();
        while (r.Read())
            for (int i = 0; i < r.FieldCount; i++) sb.Append(r.IsDBNull(i) ? "~" : r.GetValue(i)).Append('|');
        return sb.ToString();
    }
}
