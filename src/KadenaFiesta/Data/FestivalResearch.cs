using System.Text.RegularExpressions;
using KadenaFiesta.Domain;

namespace KadenaFiesta.Data;

public sealed record ResearchSource(string Title, string Publisher, string Url);

public sealed record ResearchPhoto(string File, string Author, string License, string LicenseUrl, string FilePage, string Caption)
{
    public string Path => "/img/festivals/" + File;
    public string Credit => $"Photo: {Author}, {License} via Wikimedia Commons";
}

public sealed record FestivalResearch(
    string Name,
    string Overview,
    string[] History,
    string[] Highlights,
    string Why,
    string[] Practical,
    string[] DidYouKnow,
    ResearchSource[] Sources,
    string Confidence,
    string StatusNote,
    string SourceNote,
    ResearchPhoto[] Photos)
{
    public const string Sourced = "Sourced";
    public const string Limited = "Limited sources";
    public const string ConfirmLine = "Confirm details with NCCA or TPB before citing.";

    public string Status => Confidence is "high" or "medium" ? Sourced : Limited;

    public string DeckNote => Status == Sourced
        ? $"Sourced: {Sources.Length} source{(Sources.Length == 1 ? "" : "s")} listed on the last slide. {ConfirmLine}"
        : $"Limited sources: {StatusNote} {ConfirmLine}";
}

public static partial class FestivalDecks
{
    public const int HistorySplitAt = 520;

    [GeneratedRegex(@"(?<!\b(?:St|Sr|Sto|Sta|Dr|Mt|Jr|Fr|No|Gen|Pres|Mr|Mrs|Ms|vs)\.)(?<=[.!?])\s+(?=[A-Z0-9""“(])")]
    private static partial Regex SentenceBreak();

    private static readonly Dictionary<string, FestivalResearch> ByName =
        FestivalData.All.ToDictionary(f => f.Name, StringComparer.Ordinal);

    private static readonly Dictionary<string, ResearchPhoto> ByPath =
        FestivalData.All.SelectMany(f => f.Photos).ToDictionary(p => p.Path, StringComparer.OrdinalIgnoreCase);

    public static FestivalResearch? Find(string name) => ByName.TryGetValue(name, out var r) ? r : null;

    public static ResearchPhoto? PhotoAt(string? path) => path != null && ByPath.TryGetValue(path, out var p) ? p : null;

    public static string[] Sentences(string text) =>
        SentenceBreak().Split(text.Trim()).Select(s => s.Trim()).Where(s => s.Length > 0).ToArray();

    private static string Points(IEnumerable<string> lines) => string.Join("\n", lines.Select(l => "- " + l.Trim()));

    public static Slide[] Build(FestivalResearch r, string location, string dateText)
    {
        var slides = new List<Slide>();
        var cover = r.Photos.FirstOrDefault();
        slides.Add(new Slide
        {
            Layout = SlideLayouts.Title,
            Title = r.Name,
            BodyText = $"{location} · {dateText}",
            ImagePath = cover?.Path,
            ImageCredit = cover?.Credit,
        });
        slides.Add(new Slide { Title = "Overview", BodyText = Points(Sentences(r.Overview)) });

        int historyLength = r.History.Sum(h => h.Length);
        if (r.History.Length > 2 && historyLength > HistorySplitAt)
        {
            int half = (r.History.Length + 1) / 2;
            slides.Add(new Slide { Title = "History", BodyText = Points(r.History.Take(half)) });
            slides.Add(new Slide { Title = "History, continued", BodyText = Points(r.History.Skip(half)) });
        }
        else
        {
            slides.Add(new Slide { Title = "History", BodyText = Points(r.History) });
        }

        slides.Add(new Slide { Title = "Highlights", BodyText = Points(r.Highlights) });

        foreach (var photo in r.Photos)
            slides.Add(new Slide
            {
                Layout = SlideLayouts.Image,
                Title = "In pictures",
                BodyText = photo.Caption,
                ImagePath = photo.Path,
                ImageCredit = photo.Credit,
            });

        slides.Add(new Slide { Title = "Why it is celebrated", BodyText = Points(Sentences(r.Why)) });
        slides.Add(new Slide { Title = "When and where", BodyText = Points(r.Practical) });
        if (r.DidYouKnow.Length > 0)
            slides.Add(new Slide { Title = "Did you know?", BodyText = Points(r.DidYouKnow) });

        var sources = r.Sources.Select(s => $"{s.Publisher}: {s.Title}").ToList();
        sources.Add(r.Status == FestivalResearch.Sourced ? "Status: Sourced" : $"Status: Limited sources. {r.StatusNote}");
        if (r.SourceNote.Length > 0) sources.Add("Source note: " + r.SourceNote);
        sources.Add(FestivalResearch.ConfirmLine);
        slides.Add(new Slide { Title = "Sources", BodyText = Points(sources) });
        return slides.ToArray();
    }
}
