namespace KadenaFiesta.Domain;

public static class SlideLayouts
{
    public const string Title = "title";
    public const string Bullets = "bullets";
    public const string Image = "image";
    public static readonly string[] All = { Title, Bullets, Image };

    public static string Label(string layout) => layout switch
    {
        Title => "Title slide",
        Image => "Picture and text",
        _ => "Bulleted points",
    };

    public static string Normalize(string? layout) => layout != null && Array.IndexOf(All, layout) >= 0 ? layout : Bullets;
}

public sealed class Slide
{
    public long Id { get; set; }
    public string Title { get; set; } = "";
    public string BodyText { get; set; } = "";
    public string? ImagePath { get; set; }
    public string? ImageCredit { get; set; }
    public string Layout { get; set; } = SlideLayouts.Bullets;

    public Slide Clone() => new()
    {
        Id = Id,
        Title = Title,
        BodyText = BodyText,
        ImagePath = ImagePath,
        ImageCredit = ImageCredit,
        Layout = Layout,
    };

    public string[] BodyLines()
    {
        var parts = (BodyText ?? "").Replace("\r\n", "\n").Split('\n');
        var lines = new List<string>(parts.Length);
        foreach (var p in parts)
        {
            var t = p.Trim();
            if (t.StartsWith("- ") || t.StartsWith("* ")) t = t[2..].Trim();
            if (t.Length > 0) lines.Add(t);
        }
        return lines.ToArray();
    }

    public bool SameContentAs(Slide other) =>
        Title == other.Title && BodyText == other.BodyText && ImagePath == other.ImagePath && ImageCredit == other.ImageCredit && Layout == other.Layout;
}

public sealed class Category
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Icon { get; init; } = "sparkles";
    public int SortOrder { get; init; }
}

public sealed class Topic
{
    public int Id { get; init; }
    public int CategoryId { get; init; }
    public string CategoryName { get; init; } = "";
    public string Name { get; init; } = "";
    public string Location { get; init; } = "";
    public string Region { get; init; } = "";
    public string Month { get; init; } = "";
    public string DateText { get; init; } = "";
}

public sealed class TopicPhoto
{
    public int TopicId { get; init; }
    public int Position { get; init; }
    public string Path { get; init; } = "";
    public string Author { get; init; } = "";
    public string License { get; init; } = "";
    public string LicenseUrl { get; init; } = "";
    public string FilePage { get; init; } = "";
    public string Caption { get; init; } = "";
    public string Credit => $"Photo: {Author}, {License} via Wikimedia Commons";
}

public static class VersionTypes
{
    public const string Original = "ORIGINAL";
    public const string Revised = "REVISED";
}

public static class Roles
{
    public const string Admin = "ADMIN";
    public const string User = "USER";
}

public sealed class PresentationInfo
{
    public int Id { get; init; }
    public int TopicId { get; init; }
    public string VersionType { get; init; } = VersionTypes.Original;
    public int VersionNo { get; init; }
    public string Title { get; init; } = "";
    public int SavedBy { get; init; }
    public string SavedByName { get; init; } = "";
    public DateTime SavedAt { get; init; }
    public int? BasedOnPresentationId { get; init; }
    public string SourceNote { get; init; } = "";
    public int SlideCount { get; init; }
    public string Label => VersionType == VersionTypes.Original ? "Original" : $"Revised v{VersionNo}";
}

public sealed class AppUser
{
    public int Id { get; init; }
    public string Username { get; init; } = "";
    public string Role { get; init; } = Roles.User;
    public bool IsAdmin => Role == Roles.Admin;
}
