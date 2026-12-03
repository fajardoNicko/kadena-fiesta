using KadenaFiesta.Data;
using KadenaFiesta.Domain;
using KadenaFiesta.Services;
using KadenaFiesta.Structures;

namespace KadenaFiesta.Tests;

public sealed class TestDb : IDisposable
{
    public string Dir { get; } = Path.Combine(Path.GetTempPath(), "kadena-tests-" + Guid.NewGuid().ToString("N"));
    public KadenaDb Db { get; }
    public DateTime Now = new(2026, 12, 3, 9, 0, 0);

    public TestDb(bool legacyDecks = false)
    {
        Db = new KadenaDb(Path.Combine(Dir, "kadena_fiesta.db"));
        Db.EnsureCreated(new SeedAccounts { AdminPassword = "admin-pass-1", UserPassword = "user-pass-1" });
        if (legacyDecks) InstallLegacyDecks();
    }

    public void InstallLegacyDecks()
    {
        using var conn = Db.Open();
        using var tx = conn.BeginTransaction();
        foreach (var (topic, slides) in LegacyDecks.All)
        {
            long id = KadenaDb.Scalar<long>(conn, tx,
                "SELECT presentation_id FROM presentations p JOIN topics t ON t.topic_id = p.topic_id WHERE t.name = $n AND version_type = 'ORIGINAL'", ("$n", topic));
            var list = new SlideList();
            foreach (var (layout, title, body) in slides) list.AddLast(new Slide { Layout = layout, Title = title, BodyText = body });
            SlideStore.Write(conn, tx, id, list, "2026-11-01 08:00:00");
            KadenaDb.Exec(conn, tx, "UPDATE presentations SET title = $t, source_note = $n, seed_version = NULL WHERE presentation_id = $id",
                ("$t", slides[0].Title), ("$n", Seed.PendingVerification), ("$id", id));
        }
        tx.Commit();
    }

    public PresentationService NewService() => new(Db, () => Now);

    public void RemoveOriginal(string topicName)
    {
        using var conn = Db.Open();
        KadenaDb.Exec(conn, null,
            "DELETE FROM presentations WHERE version_type = 'ORIGINAL' AND topic_id = (SELECT topic_id FROM topics WHERE name = $n)",
            ("$n", topicName));
    }

    public Actor ActorFor(string username)
    {
        var u = new UserAccounts(Db).Find(username)!;
        return new Actor(u.Id, u.Username, u.Role);
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        try { Directory.Delete(Dir, true); } catch (IOException) { }
    }
}

public sealed class PersistenceTests : IDisposable
{
    private readonly TestDb _t = new(legacyDecks: true);
    public void Dispose() => _t.Dispose();

    private static Slide S(string title, string body = "") => new() { Title = title, BodyText = body };

    private static (string, string, string)[] Content(SlideList list) =>
        list.TraverseForward().Select(s => (s.Title, s.BodyText, s.Layout)).ToArray();

    [Fact]
    public void Seed_creates_8_categories_and_42_appendix_topics()
    {
        var svc = _t.NewService();
        Assert.Equal(8, svc.Categories.Length);
        Assert.Equal("Religious / Patron Saint", svc.Categories[0].Name);
        Assert.Equal("Islamic / Muslim", svc.Categories[7].Name);
        Assert.Equal(42, svc.Topics.Length);
        Assert.Equal(new[] { 9, 7, 6, 4, 3, 6, 4, 3 }, svc.Categories.Select(c => svc.TopicsIn(c.Id).Length));
        var sinulog = svc.Topics.Single(t => t.Name == "Sinulog");
        Assert.Equal("Cebu City", sinulog.Location);
        Assert.Equal("Region VII – Central Visayas", sinulog.Region);
        Assert.Equal("3rd Sunday", sinulog.DateText);
        var lantern = svc.Topics.Single(t => t.Name == "Giant Lantern Festival");
        Assert.Equal("Holiday & Christmas", lantern.CategoryName);
        Assert.Equal("Before Christmas Eve", lantern.DateText);
        Assert.Equal("Las Piñas City", svc.Topics.Single(t => t.Name == "International Bamboo Organ Festival").Location);
    }

    [Fact]
    public void Seeded_originals_are_rebuilt_as_linked_lists_with_consistent_pointers()
    {
        var svc = _t.NewService();
        foreach (var name in new[] { "Giant Lantern Festival", "Simbang Gabi", "Sinulog", "Pahiyas" })
        {
            var topic = svc.Topics.Single(t => t.Name == name);
            var deck = svc.GetOriginal(topic.Id)!;
            Assert.Equal(VersionTypes.Original, deck.Info.VersionType);
            Assert.Equal(Seed.PendingVerification, deck.Info.SourceNote);
            Assert.InRange(deck.Slides.Count, 3, 4);
            ListAssert.Integrity(deck.Slides);
            Assert.Equal(SlideLayouts.Title, deck.Slides.Head!.Data.Layout);
        }
        foreach (var topic in svc.Topics)
        {
            var deck = svc.GetOriginal(topic.Id);
            Assert.NotNull(deck);
            Assert.Equal(SlideLayouts.Title, deck!.Slides.Head!.Data.Layout);
            ListAssert.Integrity(deck.Slides);
        }
    }

    [Fact]
    public void Slide_rows_mirror_the_node_pointers()
    {
        var svc = _t.NewService();
        var deck = svc.GetOriginal(svc.Topics.Single(t => t.Name == "Sinulog").Id)!;
        using var conn = _t.Db.Open();
        int pos = 1;
        for (var n = deck.Slides.Head; n != null; n = n.Next, pos++)
        {
            using var cmd = KadenaDb.Command(conn, null, "SELECT position, prev_slide_id, next_slide_id FROM slides WHERE slide_id = $id", ("$id", n.Data.Id));
            using var r = cmd.ExecuteReader();
            Assert.True(r.Read());
            Assert.Equal(pos, r.GetInt32(0));
            Assert.Equal(n.Prev?.Data.Id, r.IsDBNull(1) ? null : r.GetInt64(1));
            Assert.Equal(n.Next?.Data.Id, r.IsDBNull(2) ? null : r.GetInt64(2));
        }
    }

    [Fact]
    public void Revised_versions_persist_after_restart_and_original_is_unchanged()
    {
        var svc = _t.NewService();
        var user = _t.ActorFor("user");
        var topic = svc.Topics.Single(t => t.Name == "Simbang Gabi");
        var originalBefore = Content(svc.GetOriginal(topic.Id)!.Slides);

        var revised = svc.CopyOriginal(topic.Id);
        revised.Edit(revised.Head!, S("Simbang Gabi, revised", "My own subtitle"));
        revised.Remove(revised.NodeAt(2)!);
        revised.AddLast(S("Salamat!", "Thank you for listening"));
        revised.MoveLeft(revised.Tail!);
        var v1 = svc.SaveRevision(user, topic.Id, revised, svc.GetOriginal(topic.Id)!.Info.Id);
        Assert.Equal(1, v1.VersionNo);
        Assert.Equal("Revised v1", v1.Label);

        revised.AddFirst(S("Opening"));
        _t.Now = _t.Now.AddMinutes(5);
        var v2 = svc.SaveRevision(user, topic.Id, revised, v1.Id);
        Assert.Equal(2, v2.VersionNo);
        Assert.Equal(v1.Id, v2.BasedOnPresentationId);

        Assert.Equal(originalBefore, Content(svc.GetOriginal(topic.Id)!.Slides));

        var restarted = _t.NewService();
        Assert.Equal(originalBefore, Content(restarted.GetOriginal(topic.Id)!.Slides));
        var versions = restarted.RevisionsFor(topic.Id, user.UserId);
        Assert.Equal(new[] { 2, 1 }, versions.Select(v => v.VersionNo));
        Assert.Equal(new DateTime(2026, 12, 3, 9, 5, 0), versions[0].SavedAt);

        var loaded1 = restarted.LoadPresentation(v1.Id)!;
        ListAssert.Titles(loaded1.Slides, "Simbang Gabi, revised", "Nine days of Mass", "Salamat!", "Roots");
        var loaded2 = restarted.LoadPresentation(v2.Id)!;
        ListAssert.Titles(loaded2.Slides, "Opening", "Simbang Gabi, revised", "Nine days of Mass", "Salamat!", "Roots");
        Assert.Equal(5, loaded2.Info.SlideCount);
    }

    [Fact]
    public void Saving_does_not_alias_the_working_list()
    {
        var svc = _t.NewService();
        var user = _t.ActorFor("user");
        var topic = svc.Topics.Single(t => t.Name == "Pahiyas");
        var working = svc.CopyOriginal(topic.Id);
        var v1 = svc.SaveRevision(user, topic.Id, working, null);
        working.Head!.Data.Title = "Edited after save";
        working.Remove(working.Tail!);
        var reloaded = svc.LoadPresentation(v1.Id)!;
        Assert.Equal("Pahiyas Festival", reloaded.Slides.Head!.Data.Title);
        Assert.Equal(3, reloaded.Slides.Count);
    }

    [Fact]
    public void Versions_are_numbered_per_user_and_topic()
    {
        var svc = _t.NewService();
        var user = _t.ActorFor("user");
        var admin = _t.ActorFor("admin");
        var sinulog = svc.Topics.Single(t => t.Name == "Sinulog");
        var pahiyas = svc.Topics.Single(t => t.Name == "Pahiyas");
        svc.SaveRevision(user, sinulog.Id, svc.CopyOriginal(sinulog.Id), null);
        svc.SaveRevision(user, sinulog.Id, svc.CopyOriginal(sinulog.Id), null);
        var adminV = svc.SaveRevision(admin, sinulog.Id, svc.CopyOriginal(sinulog.Id), null);
        var otherTopic = svc.SaveRevision(user, pahiyas.Id, svc.CopyOriginal(pahiyas.Id), null);
        Assert.Equal(1, adminV.VersionNo);
        Assert.Equal(1, otherTopic.VersionNo);
        Assert.Equal(2, svc.RevisionsFor(sinulog.Id, user.UserId).Length);
        Assert.Equal(3, svc.RevisionsBy(user.UserId).Length);
    }

    [Fact]
    public void Empty_or_invalid_decks_are_rejected()
    {
        _t.RemoveOriginal("Moriones");
        var svc = _t.NewService();
        var user = _t.ActorFor("user");
        var topic = svc.Topics.Single(t => t.Name == "Sinulog");
        Assert.Throws<KadenaException>(() => svc.SaveRevision(user, topic.Id, new SlideList(), null));
        var bad = new SlideList();
        bad.AddLast(S("   "));
        Assert.Throws<KadenaException>(() => svc.SaveRevision(user, topic.Id, bad, null));
        Assert.Empty(svc.RevisionsFor(topic.Id, user.UserId));
        Assert.Throws<KadenaException>(() => svc.CopyOriginal(svc.Topics.Single(t => t.Name == "Moriones").Id));
    }

    [Fact]
    public void Broken_pointer_rows_are_detected_on_load()
    {
        var svc = _t.NewService();
        var topic = svc.Topics.Single(t => t.Name == "Sinulog");
        var id = svc.GetOriginal(topic.Id)!.Info.Id;
        using (var conn = _t.Db.Open())
        {
            var second = KadenaDb.Scalar<long>(conn, null, "SELECT slide_id FROM slides WHERE presentation_id = $p AND position = 2", ("$p", id));
            KadenaDb.Exec(conn, null, "UPDATE slides SET prev_slide_id = NULL WHERE slide_id = $s", ("$s", second));
        }
        Assert.Throws<InvalidDataException>(() => svc.LoadPresentation(id));
    }

    [Fact]
    public void Seeded_accounts_use_bcrypt_and_registration_validates()
    {
        var accounts = new UserAccounts(_t.Db);
        Assert.Equal(Roles.Admin, accounts.Verify("admin", "admin-pass-1")!.Role);
        Assert.Equal(Roles.User, accounts.Verify("user", "user-pass-1")!.Role);
        Assert.Null(accounts.Verify("admin", "wrong"));
        using (var conn = _t.Db.Open())
            Assert.StartsWith("$2", KadenaDb.Scalar<string>(conn, null, "SELECT password_hash FROM users WHERE username = 'admin'"));
        var maria = accounts.Register("maria", "pasko2026!", "pasko2026!");
        Assert.Equal(Roles.User, maria.Role);
        Assert.NotNull(accounts.Verify("MARIA", "pasko2026!"));
        Assert.Throws<KadenaException>(() => accounts.Register("maria", "pasko2026!", "pasko2026!"));
        Assert.Throws<KadenaException>(() => accounts.Register("x", "pasko2026!", "pasko2026!"));
        Assert.Throws<KadenaException>(() => accounts.Register("juan", "short", "short"));
        Assert.Throws<KadenaException>(() => accounts.Register("juan", "longenough1", "different1"));
    }

    [Fact]
    public void EnsureCreated_twice_does_not_duplicate_seed()
    {
        _t.Db.EnsureCreated(new SeedAccounts { AdminPassword = "admin-pass-1", UserPassword = "user-pass-1" });
        var svc = _t.NewService();
        Assert.Equal(42, svc.Topics.Length);
        Assert.Equal(2, new UserAccounts(_t.Db).Count());
    }
}
