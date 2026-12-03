using KadenaFiesta.Domain;
using KadenaFiesta.Infrastructure;
using KadenaFiesta.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KadenaFiesta.Controllers;

[Authorize(Roles = Roles.Admin)]
[Route("topic/{id:int}/original")]
public sealed class OriginalController : Controller
{
    private readonly PresentationService _presentations;
    private readonly ImageUploads _uploads;

    public OriginalController(PresentationService presentations, ImageUploads uploads)
    {
        _presentations = presentations;
        _uploads = uploads;
    }

    [HttpPost("create")]
    public IActionResult Create(int id) => Run(id, () =>
    {
        _presentations.CreateOriginal(User.ToActor()!, id);
        TempData["Success"] = "Original created with a title slide. Add the festival information slide by slide — every change is saved right away.";
        return 0;
    });

    [HttpPost("add")]
    public Task<IActionResult> Add(int id, SlideForm form, string where, int s) => RunAsync(id, async () =>
    {
        var image = await _uploads.SaveAsync(form.Image);
        int index = _presentations.AddOriginalSlide(User.ToActor()!, id, where, s - 1, ToSlide(form, image));
        TempData["Success"] = $"Original slide {index + 1} added and saved.";
        return index;
    });

    [HttpPost("edit")]
    public Task<IActionResult> Edit(int id, SlideForm form, int s) => RunAsync(id, async () =>
    {
        var current = _presentations.GetOriginal(id)?.Slides.NodeAt(s - 1)?.Data;
        var image = await _uploads.SaveAsync(form.Image) ?? (form.RemoveImage ? null : current?.ImagePath);
        int index = _presentations.EditOriginalSlide(User.ToActor()!, id, s - 1, ToSlide(form, image));
        TempData["Success"] = $"Original slide {index + 1} updated and saved.";
        return index;
    });

    [HttpPost("delete")]
    public IActionResult Delete(int id, int s) => Run(id, () =>
    {
        int index = _presentations.DeleteOriginalSlide(User.ToActor()!, id, s - 1);
        TempData["Success"] = $"Original slide {s} deleted. Existing revised copies keep their own slides.";
        return index;
    });

    [HttpPost("move")]
    public IActionResult Move(int id, int s, string dir) => Run(id, () =>
    {
        int index = _presentations.MoveOriginalSlide(User.ToActor()!, id, s - 1, dir == "left");
        TempData["Success"] = $"Original slide moved to position {index + 1}.";
        return index;
    });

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
        try { return Redirect($"/topic/{id}?s={action() + 1}"); }
        catch (KadenaException ex) { TempData["Error"] = ex.Message; }
        catch (RoleException ex) { TempData["Error"] = ex.Message; }
        return Redirect($"/topic/{id}");
    }

    private async Task<IActionResult> RunAsync(int id, Func<Task<int>> action)
    {
        if (_presentations.FindTopic(id) == null) return NotFound();
        try { return Redirect($"/topic/{id}?s={await action() + 1}"); }
        catch (KadenaException ex) { TempData["Error"] = ex.Message; }
        catch (RoleException ex) { TempData["Error"] = ex.Message; }
        return Redirect($"/topic/{id}");
    }
}
