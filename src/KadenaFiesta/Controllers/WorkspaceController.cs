using KadenaFiesta.Domain;
using KadenaFiesta.Infrastructure;
using KadenaFiesta.Services;
using KadenaFiesta.Structures;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KadenaFiesta.Controllers;

public static class DeckModes
{
    public const string Original = "original";
    public const string Revised = "revised";
    public const string Version = "version";
}

public sealed class SidebarModel
{
    public Category[] Categories { get; init; } = Array.Empty<Category>();
    public Topic[] Topics { get; init; } = Array.Empty<Topic>();
    public int? ActiveTopicId { get; init; }
    public HashSet<int> WithOriginal { get; init; } = new();
}

public sealed class HomeModel
{
    public required SidebarModel Sidebar { get; init; }
    public int OriginalCount { get; init; }
    public int RevisionCount { get; init; }
    public Topic[] Featured { get; init; } = Array.Empty<Topic>();
}

public sealed class SlideForm
{
    public string Title { get; set; } = "";
    public string BodyText { get; set; } = "";
    public string Layout { get; set; } = SlideLayouts.Bullets;
    public IFormFile? Image { get; set; }
    public bool RemoveImage { get; set; }
}

public sealed class DeckModel
{
    public required SidebarModel Sidebar { get; init; }
    public required Topic Topic { get; init; }
    public required string Mode { get; init; }
    public SlideNode[] Nodes { get; init; } = Array.Empty<SlideNode>();
    public int Count { get; init; }
    public int Selected { get; init; }
    public PresentationInfo? Original { get; init; }
    public PresentationInfo? Version { get; init; }
    public RevisionWorkspace? Workspace { get; init; }
    public PresentationInfo[] Versions { get; init; } = Array.Empty<PresentationInfo>();
    public bool SignedIn { get; init; }
    public bool CanEditOriginal { get; init; }
    public bool HasOriginal => Original != null;
    public SlideNode? CurrentNode => Count > 0 ? Nodes[Selected] : null;
    public Slide? Current => CurrentNode?.Data;
    public bool Editable => Mode == DeckModes.Revised ? Workspace != null : Mode == DeckModes.Original && CanEditOriginal && HasOriginal;
    public string PageUrl => Mode switch
    {
        DeckModes.Revised => $"/topic/{Topic.Id}/revised",
        DeckModes.Version => $"/version/{Version!.Id}",
        _ => $"/topic/{Topic.Id}",
    };
    public string ActionBase => Mode == DeckModes.Revised ? $"/topic/{Topic.Id}/revised" : $"/topic/{Topic.Id}/original";
    public string SlideUrl(int index) => $"{PageUrl}?s={index + 1}";
}

[Route("")]
public sealed class WorkspaceController : Controller
{
    private readonly PresentationService _presentations;
    private readonly RevisionEditor _editor;
    private readonly ImageUploads _uploads;

    public WorkspaceController(PresentationService presentations, RevisionEditor editor, ImageUploads uploads)
    {
        _presentations = presentations;
        _editor = editor;
        _uploads = uploads;
    }

    private SidebarModel Sidebar(int? topicId)
    {
        var with = new HashSet<int>();
        foreach (var t in _presentations.Topics) if (_presentations.HasOriginal(t.Id)) with.Add(t.Id);
        return new SidebarModel { Categories = _presentations.Categories, Topics = _presentations.Topics, ActiveTopicId = topicId, WithOriginal = with };
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        var sidebar = Sidebar(null);
        return View(new HomeModel
        {
            Sidebar = sidebar,
            OriginalCount = sidebar.WithOriginal.Count,
            RevisionCount = _presentations.RevisionCount(),
            Featured = _presentations.Topics.Where(t => sidebar.WithOriginal.Contains(t.Id)).ToArray(),
        });
    }

    [HttpGet("topic/{id:int}")]
    public IActionResult Original(int id, int s = 1)
    {
        var topic = _presentations.FindTopic(id);
        if (topic == null) return NotFound();
        var deck = _presentations.GetOriginal(id);
        var nodes = deck?.Slides.Nodes() ?? Array.Empty<SlideNode>();
        var actor = User.ToActor();
        return View("Deck", new DeckModel
        {
            Sidebar = Sidebar(id), Topic = topic, Mode = DeckModes.Original, Nodes = nodes, Count = deck?.Slides.Count ?? 0,
            Selected = Clamp(s - 1, nodes.Length), Original = deck?.Info, SignedIn = actor != null,
            CanEditOriginal = actor?.IsAdmin == true,
            Workspace = actor == null ? null : _editor.Get(actor, id),
        });
    }

    [Authorize, HttpGet("topic/{id:int}/revised")]
    public IActionResult Revised(int id, int? s)
    {
        var topic = _presentations.FindTopic(id);
        if (topic == null) return NotFound();
        var actor = User.ToActor()!;
        var workspace = _editor.Get(actor, id);
        SlideNode[] nodes;
        int selected;
        if (workspace != null)
        {
            lock (workspace.Sync)
            {
                nodes = workspace.Slides.Nodes();
                selected = Clamp(s.HasValue ? s.Value - 1 : workspace.Selected, nodes.Length);
                workspace.Selected = selected;
            }
        }
        else
        {
            nodes = Array.Empty<SlideNode>();
            selected = 0;
        }
        return View("Deck", new DeckModel
        {
            Sidebar = Sidebar(id), Topic = topic, Mode = DeckModes.Revised, Nodes = nodes, Count = nodes.Length, Selected = selected,
            Original = _presentations.GetOriginal(id)?.Info, Workspace = workspace, SignedIn = true, CanEditOriginal = actor.IsAdmin,
            Versions = _presentations.RevisionsFor(id, actor.UserId),
        });
    }

    [Authorize, HttpGet("version/{pid:int}")]
    public IActionResult Version(int pid, int s = 1)
    {
        var deck = _presentations.LoadPresentation(pid);
        if (deck == null || deck.Info.VersionType != VersionTypes.Revised) return NotFound();
        var actor = User.ToActor()!;
        if (deck.Info.SavedBy != actor.UserId && !actor.IsAdmin) return Forbid();
        var topic = _presentations.FindTopic(deck.Info.TopicId)!;
        var nodes = deck.Slides.Nodes();
        return View("Deck", new DeckModel
        {
            Sidebar = Sidebar(topic.Id), Topic = topic, Mode = DeckModes.Version, Nodes = nodes, Count = deck.Slides.Count,
            Selected = Clamp(s - 1, nodes.Length), Original = _presentations.GetOriginal(topic.Id)?.Info, Version = deck.Info,
            Workspace = _editor.Get(actor, topic.Id), SignedIn = true, CanEditOriginal = actor.IsAdmin,
            Versions = _presentations.RevisionsFor(topic.Id, deck.Info.SavedBy),
        });
    }

    [Authorize, HttpGet("versions")]
    public IActionResult Versions()
    {
        var actor = User.ToActor()!;
        ViewData["Sidebar"] = Sidebar(null);
        return View(_presentations.RevisionsBy(actor.UserId));
    }

    [Authorize, HttpPost("topic/{id:int}/revised/start")]
    public IActionResult Start(int id) => Run(id, () =>
    {
        var w = _editor.StartFromOriginal(User.ToActor()!, id);
        TempData["Success"] = $"Revised copy ready: {w.Slides.Count} brand-new slide nodes copied from the Original. Edit away — the Original stays untouched.";
        return 0;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/open/{pid:int}")]
    public IActionResult Open(int id, int pid) => Run(id, () =>
    {
        var w = _editor.OpenVersion(User.ToActor()!, id, pid);
        TempData["Success"] = $"{w.SourceLabel} is open in the editor. Saving creates a new version; {w.SourceLabel} itself is kept.";
        return 0;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/add")]
    public Task<IActionResult> Add(int id, SlideForm form, string where, int s) => RunAsync(id, async () =>
    {
        var image = await _uploads.SaveAsync(form.Image);
        int index = _editor.Add(User.ToActor()!, id, where, s - 1, ToSlide(form, image));
        TempData["Success"] = $"Slide added as slide {index + 1}. Remember to save your revision.";
        return index;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/edit")]
    public Task<IActionResult> Edit(int id, SlideForm form, int s) => RunAsync(id, async () =>
    {
        var actor = User.ToActor()!;
        var current = _editor.Get(actor, id)?.Slides.NodeAt(s - 1)?.Data;
        var image = await _uploads.SaveAsync(form.Image) ?? (form.RemoveImage ? null : current?.ImagePath);
        int index = _editor.Edit(actor, id, s - 1, ToSlide(form, image));
        TempData["Success"] = $"Slide {index + 1} updated.";
        return index;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/delete")]
    public IActionResult Delete(int id, int s) => Run(id, () =>
    {
        int index = _editor.Delete(User.ToActor()!, id, s - 1);
        TempData["Success"] = $"Slide {s} removed — its neighbours are now linked to each other.";
        return index;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/move")]
    public IActionResult Move(int id, int s, string dir) => Run(id, () =>
    {
        int index = _editor.Move(User.ToActor()!, id, s - 1, dir == "left");
        TempData["Success"] = $"Slide moved to position {index + 1}.";
        return index;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/save")]
    public IActionResult Save(int id) => Run(id, () =>
    {
        var info = _editor.Save(User.ToActor()!, id);
        TempData["Success"] = $"Salamat! Saved as {info.Label} on {Fmt.Date(info.SavedAt)}. The Original is unchanged.";
        return _editor.Get(User.ToActor()!, id)?.Selected ?? 0;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/reset")]
    public IActionResult Reset(int id) => Run(id, () =>
    {
        _editor.ResetToOriginal(User.ToActor()!, id);
        TempData["Success"] = "Reset to Original: your working copy was rebuilt from a fresh deep copy of the Original.";
        return 0;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/discard")]
    public IActionResult Discard(int id)
    {
        _editor.Discard(User.ToActor()!, id);
        TempData["Info"] = "Unsaved changes discarded. Your saved versions are still listed below.";
        return Redirect($"/topic/{id}/revised");
    }

    private static Slide ToSlide(SlideForm form, string? image) => new()
    {
        Title = (form.Title ?? "").Trim(),
        BodyText = (form.BodyText ?? "").Trim(),
        Layout = SlideLayouts.Normalize(form.Layout),
        ImagePath = image,
    };

    private IActionResult Run(int id, Func<int> action)
    {
        if (_presentations.FindTopic(id) == null) return NotFound();
        try { return Redirect($"/topic/{id}/revised?s={action() + 1}"); }
        catch (KadenaException ex) { TempData["Error"] = ex.Message; }
        catch (RoleException ex) { TempData["Error"] = ex.Message; }
        return Redirect($"/topic/{id}/revised");
    }

    private async Task<IActionResult> RunAsync(int id, Func<Task<int>> action)
    {
        if (_presentations.FindTopic(id) == null) return NotFound();
        try { return Redirect($"/topic/{id}/revised?s={await action() + 1}"); }
        catch (KadenaException ex) { TempData["Error"] = ex.Message; }
        return Redirect($"/topic/{id}/revised");
    }

    private static int Clamp(int index, int count) => count == 0 ? 0 : Math.Clamp(index, 0, count - 1);
}

public sealed class ErrorController : Controller
{
    [Route("error/{code:int?}")]
    public IActionResult Index(int? code)
    {
        Response.StatusCode = code ?? 500;
        ViewData["Code"] = code ?? 500;
        return View("~/Views/Shared/Error.cshtml");
    }
}
