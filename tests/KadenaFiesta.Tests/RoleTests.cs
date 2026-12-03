using KadenaFiesta.Domain;
using KadenaFiesta.Services;

namespace KadenaFiesta.Tests;

public sealed class RoleTests : IDisposable
{
    private readonly TestDb _t = new(legacyDecks: true);
    public void Dispose() => _t.Dispose();

    private static Slide S(string title) => new() { Title = title, BodyText = "body", Layout = SlideLayouts.Bullets };

    [Fact]
    public void User_role_cannot_modify_the_original_at_service_level()
    {
        _t.RemoveOriginal("Moriones");
        var svc = _t.NewService();
        var user = _t.ActorFor("user");
        var sinulog = svc.Topics.Single(t => t.Name == "Sinulog");
        var moriones = svc.Topics.Single(t => t.Name == "Moriones");
        var before = svc.GetOriginal(sinulog.Id)!.Slides.TraverseForward().Select(s => s.Title).ToArray();

        Assert.Throws<RoleException>(() => svc.CreateOriginal(user, moriones.Id));
        Assert.Throws<RoleException>(() => svc.AddOriginalSlide(user, sinulog.Id, InsertWhere.End, 0, S("Hacked")));
        Assert.Throws<RoleException>(() => svc.EditOriginalSlide(user, sinulog.Id, 0, S("Hacked")));
        Assert.Throws<RoleException>(() => svc.DeleteOriginalSlide(user, sinulog.Id, 0));
        Assert.Throws<RoleException>(() => svc.MoveOriginalSlide(user, sinulog.Id, 1, left: true));
        var forged = new Actor(user.UserId, "admin", Roles.User);
        Assert.Throws<RoleException>(() => svc.DeleteOriginalSlide(forged, sinulog.Id, 0));

        Assert.Equal(before, svc.GetOriginal(sinulog.Id)!.Slides.TraverseForward().Select(s => s.Title));
        Assert.Null(svc.GetOriginal(moriones.Id));
        Assert.Equal(before, _t.NewService().GetOriginal(sinulog.Id)!.Slides.TraverseForward().Select(s => s.Title));
    }

    [Fact]
    public void Admin_authors_an_original_and_it_persists_after_restart()
    {
        _t.RemoveOriginal("Moriones");
        var svc = _t.NewService();
        var admin = _t.ActorFor("admin");
        var moriones = svc.Topics.Single(t => t.Name == "Moriones");

        var deck = svc.CreateOriginal(admin, moriones.Id);
        Assert.Equal(1, deck.Slides.Count);
        Assert.Equal(SlideLayouts.Title, deck.Slides.Head!.Data.Layout);
        Assert.Throws<KadenaException>(() => svc.CreateOriginal(admin, moriones.Id));

        Assert.Equal(1, svc.AddOriginalSlide(admin, moriones.Id, InsertWhere.End, 0, S("Masks")));
        Assert.Equal(1, svc.AddOriginalSlide(admin, moriones.Id, InsertWhere.After, 0, S("Where")));
        Assert.Equal(0, svc.AddOriginalSlide(admin, moriones.Id, InsertWhere.Start, 0, S("Intro")));
        svc.EditOriginalSlide(admin, moriones.Id, 3, S("Masks and costumes"));
        Assert.Equal(1, svc.MoveOriginalSlide(admin, moriones.Id, 0, left: false));
        Assert.Equal(2, svc.DeleteOriginalSlide(admin, moriones.Id, 2));

        var restarted = _t.NewService();
        ListAssert.Titles(restarted.GetOriginal(moriones.Id)!.Slides, "Moriones", "Intro", "Masks and costumes");
    }

    [Fact]
    public void Admin_editing_original_never_changes_existing_revisions_or_working_copies()
    {
        var svc = _t.NewService();
        var admin = _t.ActorFor("admin");
        var user = _t.ActorFor("user");
        var editor = new RevisionEditor(svc, new WorkspaceStore());
        var topic = svc.Topics.Single(t => t.Name == "Pahiyas");

        var working = editor.StartFromOriginal(user, topic.Id);
        var v1 = editor.Save(user, topic.Id);
        svc.EditOriginalSlide(admin, topic.Id, 0, S("Pahiyas 2027"));
        svc.DeleteOriginalSlide(admin, topic.Id, 2);

        Assert.Equal("Pahiyas Festival", working.Slides.Head!.Data.Title);
        Assert.Equal(3, working.Slides.Count);
        Assert.Equal("Pahiyas Festival", svc.LoadPresentation(v1.Id)!.Slides.Head!.Data.Title);
        editor.ResetToOriginal(user, topic.Id);
        ListAssert.Titles(working.Slides, "Pahiyas 2027", "A harvest thanksgiving");
    }

    [Fact]
    public void Original_must_keep_at_least_one_slide()
    {
        _t.RemoveOriginal("Kadayawan");
        var svc = _t.NewService();
        var admin = _t.ActorFor("admin");
        var topic = svc.Topics.Single(t => t.Name == "Kadayawan");
        svc.CreateOriginal(admin, topic.Id);
        Assert.Throws<KadenaException>(() => svc.DeleteOriginalSlide(admin, topic.Id, 0));
        Assert.Equal(1, svc.GetOriginal(topic.Id)!.Slides.Count);
    }
}
