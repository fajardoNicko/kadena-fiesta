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
    public Dictionary<int, TopicPhoto> CoverPhotos { get; init; } = new();
}

public sealed class CreditsModel
{
    public Topic[] Topics { get; init; } = Array.Empty<Topic>();
    public TopicPhoto[] Photos { get; init; } = Array.Empty<TopicPhoto>();
}

public sealed class PresentModel
{
    public required Topic Topic { get; init; }
    public required string Label { get; init; }
    public required bool Revised { get; init; }
    public Slide[] Slides { get; init; } = Array.Empty<Slide>();
    public int Start { get; init; }
    public string ExitUrl { get; init; } = "/";
}

public sealed class SlideForm
{
    public string Title { get; set; } = "";
    public string BodyText { get; set; } = "";
    public string Layout { get; set; } = SlideLayouts.Bullets;
    public IFormFile? Image { get; set; }
    public string? ImageCredit { get; set; }
    public bool RemoveImage { get; set; }

    public Slide ToSlide(string? image, string? credit) => new()
    {
        Title = (Title ?? "").Trim(),
        BodyText = (BodyText ?? "").Trim(),
        Layout = SlideLayouts.Normalize(Layout),
        ImagePath = image,
        ImageCredit = image == null || string.IsNullOrWhiteSpace(credit) ? null : credit.Trim(),
    };

    public async Task<Slide> BuildAsync(ImageUploads uploads, Slide? current)
    {
        var uploaded = await uploads.SaveAsync(Image);
        if (uploaded != null) return ToSlide(uploaded, ImageCredit);
        if (RemoveImage || current == null) return ToSlide(null, null);
        return ToSlide(current.ImagePath, current.ImageCredit);
    }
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
    public string PresentUrl => Mode switch
    {
        DeckModes.Revised => $"/topic/{Topic.Id}/present?from=revised&s={Selected + 1}",
        DeckModes.Version => $"/version/{Version!.Id}/present?s={Selected + 1}",
        _ => $"/topic/{Topic.Id}/present?s={Selected + 1}",
    };
}

[Route("")]
public sealed class WorkspaceController : Controller
{
    private readonly PresentationService _presentations;
    private readonly RevisionEditor _editor;
    private readonly ImageUploads _uploads;
    private readonly FiestackImporter _importer;

    public WorkspaceController(PresentationService presentations, RevisionEditor editor, ImageUploads uploads, FiestackImporter importer)
    {
        _presentations = presentations;
        _editor = editor;
        _uploads = uploads;
        _importer = importer;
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
            CoverPhotos = _presentations.Photos.GroupBy(p => p.TopicId).ToDictionary(g => g.Key, g => g.First()),
        });
    }

    [HttpGet("credits")]
    public IActionResult Credits()
    {
        ViewData["Sidebar"] = Sidebar(null);
        return View(new CreditsModel { Topics = _presentations.Topics, Photos = _presentations.Photos });
    }

    [HttpGet("how-it-works")]
    public IActionResult HowItWorks()
    {
        ViewData["Sidebar"] = Sidebar(null);
        var sample = _presentations.Topics.Select(t => _presentations.GetOriginal(t.Id)).FirstOrDefault(d => d != null);
        return View(sample);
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
        TempData["Success"] = $"Revised copy ready: {w.Slides.Count} slides copied from the Original. Edit away: the Original stays untouched.";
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
        int index = _editor.Add(User.ToActor()!, id, where, s - 1, await form.BuildAsync(_uploads, null));
        TempData["Success"] = $"Slide added as slide {index + 1}. Remember to save your revision.";
        return index;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/edit")]
    public Task<IActionResult> Edit(int id, SlideForm form, int s) => RunAsync(id, async () =>
    {
        var actor = User.ToActor()!;
        var current = _editor.Get(actor, id)?.Slides.NodeAt(s - 1)?.Data;
        int index = _editor.Edit(actor, id, s - 1, await form.BuildAsync(_uploads, current));
        TempData["Success"] = $"Slide {index + 1} updated.";
        return index;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/delete")]
    public IActionResult Delete(int id, int s) => Run(id, () =>
    {
        int index = _editor.Delete(User.ToActor()!, id, s - 1);
        TempData["Success"] = $"Slide {s} removed.";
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
        TempData["Success"] = "Reset to Original: your working copy now matches the Original again.";
        return 0;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/undo")]
    public IActionResult Undo(int id) => Run(id, () =>
    {
        int index = _editor.UndoLast(User.ToActor()!, id);
        TempData["Info"] = "Undone. Your previous change was reversed.";
        return index;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/redo")]
    public IActionResult Redo(int id) => Run(id, () =>
    {
        int index = _editor.RedoLast(User.ToActor()!, id);
        TempData["Info"] = "Redone.";
        return index;
    });

    [Authorize, HttpPost("topic/{id:int}/revised/import")]
    public IActionResult Import(int id, int s) => Run(id, () =>
    {
        var topic = _presentations.FindTopic(id)!;
        var result = _importer.Import(topic);
        int index = _editor.Add(User.ToActor()!, id, InsertWhere.After, s - 1, result.Slide);
        TempData[result.FromFiestack ? "Success" : "Info"] = $"{result.Message} Added as slide {index + 1}.";
        return index;
    });

    [HttpGet("topic/{id:int}/present")]
    public IActionResult Present(int id, string? from, int s = 1)
    {
        var topic = _presentations.FindTopic(id);
        if (topic == null) return NotFound();
        if (from == DeckModes.Revised)
        {
            var actor = User.ToActor();
            if (actor == null) return Challenge();
            var w = _editor.Get(actor, id);
            if (w == null) return Redirect($"/topic/{id}/revised");
            Slide[] slides;
            lock (w.Sync) slides = w.Slides.TraverseForward();
            return View(new PresentModel { Topic = topic, Label = "Revised · working copy", Revised = true, Slides = slides, Start = Clamp(s - 1, slides.Length), ExitUrl = $"/topic/{id}/revised" });
        }
        var deck = _presentations.GetOriginal(id);
        var original = deck?.Slides.TraverseForward() ?? Array.Empty<Slide>();
        return View(new PresentModel { Topic = topic, Label = "Original", Revised = false, Slides = original, Start = Clamp(s - 1, original.Length), ExitUrl = $"/topic/{id}" });
    }

    [Authorize, HttpGet("version/{pid:int}/present")]
    public IActionResult PresentVersion(int pid, int s = 1)
    {
        var deck = _presentations.LoadPresentation(pid);
        if (deck == null || deck.Info.VersionType != VersionTypes.Revised) return NotFound();
        var actor = User.ToActor()!;
        if (deck.Info.SavedBy != actor.UserId && !actor.IsAdmin) return Forbid();
        var slides = deck.Slides.TraverseForward();
        return View("Present", new PresentModel
        {
            Topic = _presentations.FindTopic(deck.Info.TopicId)!, Label = deck.Info.Label, Revised = true, Slides = slides,
            Start = Clamp(s - 1, slides.Length), ExitUrl = $"/version/{pid}",
        });
    }

    [Authorize, HttpPost("topic/{id:int}/revised/discard")]
    public IActionResult Discard(int id)
    {
        _editor.Discard(User.ToActor()!, id);
        TempData["Info"] = "Unsaved changes discarded. Your saved versions are still listed below.";
        return Redirect($"/topic/{id}/revised");
    }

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
