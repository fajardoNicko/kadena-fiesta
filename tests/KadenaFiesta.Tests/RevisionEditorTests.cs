using KadenaFiesta.Domain;
using KadenaFiesta.Services;
using KadenaFiesta.Structures;

namespace KadenaFiesta.Tests;

public sealed class RevisionEditorTests : IDisposable
{
    private readonly TestDb _t = new(legacyDecks: true);
    private readonly PresentationService _svc;
    private readonly RevisionEditor _editor;
    private readonly Actor _user;
    private readonly Topic _topic;

    public RevisionEditorTests()
    {
        _t.RemoveOriginal("Moriones");
        _svc = _t.NewService();
        _editor = new RevisionEditor(_svc, new WorkspaceStore());
        _user = _t.ActorFor("user");
        _topic = _svc.Topics.Single(t => t.Name == "Giant Lantern Festival");
    }

    public void Dispose() => _t.Dispose();

    private static Slide S(string title, string body = "text") => new() { Title = title, BodyText = body, Layout = SlideLayouts.Bullets };

    private (string, string)[] OriginalContent() =>
        _svc.GetOriginal(_topic.Id)!.Slides.TraverseForward().Select(s => (s.Title, s.BodyText)).ToArray();

    [Fact]
    public void Working_copy_shares_no_nodes_or_slides_with_the_original()
    {
        var w = _editor.StartFromOriginal(_user, _topic.Id);
        var original = _svc.GetOriginal(_topic.Id)!.Slides;
        var o = original.Head;
        for (var c = w.Slides.Head; c != null; c = c.Next, o = o!.Next)
        {
            Assert.NotSame(o, c);
            Assert.NotSame(o!.Data, c.Data);
        }
        Assert.Equal(original.Count, w.Slides.Count);
    }

    [Fact]
    public void Original_unchanged_after_revised_add_edit_delete_move_and_save()
    {
        var before = OriginalContent();
        var originalNodes = _svc.GetOriginal(_topic.Id)!.Slides.Nodes();
        _editor.StartFromOriginal(_user, _topic.Id);

        Assert.Equal(0, _editor.Add(_user, _topic.Id, InsertWhere.Start, 0, S("Welcome")));
        Assert.Equal(2, _editor.Add(_user, _topic.Id, InsertWhere.After, 1, S("Map")));
        Assert.Equal(6, _editor.Add(_user, _topic.Id, InsertWhere.End, 0, S("Salamat")));
        _editor.Edit(_user, _topic.Id, 1, S("Giant Lantern Festival 2026", "Edited subtitle"));
        Assert.Equal(3, _editor.Delete(_user, _topic.Id, 3));
        Assert.Equal(0, _editor.Move(_user, _topic.Id, 1, left: true));
        var saved = _editor.Save(_user, _topic.Id);

        Assert.Equal(before, OriginalContent());
        Assert.Equal(originalNodes, _svc.GetOriginal(_topic.Id)!.Slides.Nodes());
        ListAssert.Titles(_editor.Get(_user, _topic.Id)!.Slides,
            "Giant Lantern Festival 2026", "Welcome", "Map", "The giant parols", "Why it matters", "Salamat");

        var restarted = _t.NewService();
        Assert.Equal(before, restarted.GetOriginal(_topic.Id)!.Slides.TraverseForward().Select(s => (s.Title, s.BodyText)).ToArray());
        ListAssert.Titles(restarted.LoadPresentation(saved.Id)!.Slides,
            "Giant Lantern Festival 2026", "Welcome", "Map", "The giant parols", "Why it matters", "Salamat");
    }

    [Fact]
    public void Edits_after_saving_do_not_change_the_saved_version()
    {
        _editor.StartFromOriginal(_user, _topic.Id);
        var v1 = _editor.Save(_user, _topic.Id);
        _editor.Delete(_user, _topic.Id, 0);
        _editor.Edit(_user, _topic.Id, 0, S("Changed later"));
        Assert.Equal(4, _svc.LoadPresentation(v1.Id)!.Slides.Count);
        var v2 = _editor.Save(_user, _topic.Id);
        Assert.Equal(2, v2.VersionNo);
        Assert.Equal(v1.Id, v2.BasedOnPresentationId);
        Assert.Equal("Giant Lantern Festival", _svc.LoadPresentation(v1.Id)!.Slides.Head!.Data.Title);
        Assert.Equal("Changed later", _svc.LoadPresentation(v2.Id)!.Slides.Head!.Data.Title);
    }

    [Fact]
    public void Reset_to_original_rebuilds_a_fresh_deep_copy()
    {
        var w = _editor.StartFromOriginal(_user, _topic.Id);
        _editor.Delete(_user, _topic.Id, 0);
        _editor.Delete(_user, _topic.Id, 0);
        _editor.Add(_user, _topic.Id, InsertWhere.End, 0, S("Extra"));
        _editor.ResetToOriginal(_user, _topic.Id);
        var original = _svc.GetOriginal(_topic.Id)!.Slides;
        Assert.Equal(original.TraverseForward().Select(s => s.Title), w.Slides.TraverseForward().Select(s => s.Title));
        Assert.NotSame(original.Head, w.Slides.Head);
        Assert.NotSame(original.Head!.Data, w.Slides.Head!.Data);
        Assert.Equal("Original", w.SourceLabel);
        ListAssert.Integrity(w.Slides);
    }

    [Fact]
    public void Deleting_every_slide_leaves_an_empty_chain_that_cannot_be_saved()
    {
        _editor.StartFromOriginal(_user, _topic.Id);
        for (int i = 0; i < 4; i++) _editor.Delete(_user, _topic.Id, 0);
        var w = _editor.Get(_user, _topic.Id)!;
        Assert.Equal(0, w.Slides.Count);
        ListAssert.Integrity(w.Slides);
        Assert.Throws<KadenaException>(() => _editor.Save(_user, _topic.Id));
        Assert.Equal(0, _editor.Add(_user, _topic.Id, InsertWhere.After, 0, S("Fresh start")));
        ListAssert.Titles(w.Slides, "Fresh start");
    }

    [Fact]
    public void Invalid_edits_are_rejected_without_changing_the_chain()
    {
        var w = _editor.StartFromOriginal(_user, _topic.Id);
        Assert.Throws<KadenaException>(() => _editor.Add(_user, _topic.Id, InsertWhere.End, 0, S("  ")));
        Assert.Throws<KadenaException>(() => _editor.Edit(_user, _topic.Id, 99, S("Nope")));
        Assert.Throws<KadenaException>(() => _editor.Move(_user, _topic.Id, 0, left: true));
        Assert.Throws<KadenaException>(() => _editor.Move(_user, _topic.Id, 3, left: false));
        Assert.Throws<KadenaException>(() => _editor.Add(_user, _topic.Id, InsertWhere.End, 0, new Slide { Title = "x", ImagePath = "https://evil.example/x.png" }));
        Assert.Equal(4, w.Slides.Count);
        Assert.False(w.Dirty);
    }

    [Fact]
    public void Workspaces_are_separate_per_user_and_topic()
    {
        var admin = _t.ActorFor("admin");
        _editor.StartFromOriginal(_user, _topic.Id);
        _editor.StartFromOriginal(admin, _topic.Id);
        _editor.Delete(_user, _topic.Id, 0);
        Assert.Equal(3, _editor.Get(_user, _topic.Id)!.Slides.Count);
        Assert.Equal(4, _editor.Get(admin, _topic.Id)!.Slides.Count);
        var other = _svc.Topics.Single(t => t.Name == "Moriones");
        Assert.Null(_editor.Get(_user, other.Id));
        Assert.Throws<KadenaException>(() => _editor.StartFromOriginal(_user, other.Id));
        Assert.Throws<KadenaException>(() => _editor.Delete(_user, other.Id, 0));
    }

    [Fact]
    public void Opening_a_saved_version_copies_it_and_only_the_owner_may_open_it()
    {
        _editor.StartFromOriginal(_user, _topic.Id);
        _editor.Delete(_user, _topic.Id, 3);
        var v1 = _editor.Save(_user, _topic.Id);
        _editor.Discard(_user, _topic.Id);
        Assert.Null(_editor.Get(_user, _topic.Id));

        var w = _editor.OpenVersion(_user, _topic.Id, v1.Id);
        Assert.Equal(3, w.Slides.Count);
        Assert.Equal("Revised v1", w.SourceLabel);

        var stranger = new UserAccounts(_t.Db).Register("stranger", "pasko2026!", "pasko2026!");
        Assert.Throws<RoleException>(() => _editor.OpenVersion(new Actor(stranger.Id, stranger.Username, stranger.Role), _topic.Id, v1.Id));
        Assert.Throws<KadenaException>(() => _editor.OpenVersion(_user, _topic.Id, _svc.GetOriginal(_topic.Id)!.Info.Id));
    }
}
