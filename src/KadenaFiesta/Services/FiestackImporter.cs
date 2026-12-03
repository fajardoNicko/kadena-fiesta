using System.Text;
using KadenaFiesta.Domain;
using Microsoft.Data.Sqlite;

namespace KadenaFiesta.Services;

public sealed record ImportResult(Slide Slide, bool FromFiestack, string Message);

public sealed class FiestackImporter
{
    private static readonly string[] WantedColumns = { "name", "city_province", "location", "region", "date_text", "month", "history", "highlights", "why_celebrated", "source", "verification_status" };
    public string DatabasePath { get; }

    public FiestackImporter(string databasePath) => DatabasePath = Path.GetFullPath(databasePath);

    public static FiestackImporter FromConfig(string contentRoot, string? configured) =>
        new(Path.Combine(contentRoot, string.IsNullOrWhiteSpace(configured) ? "../../../Fiestack/src/Fiestack/App_Data/fiestack.db" : configured));

    public bool DatabaseExists => File.Exists(DatabasePath);

    public ImportResult Import(Topic topic)
    {
        if (!DatabaseExists)
            return Fallback(topic, $"Fiestack’s database was not found at {DatabasePath}, so the slide uses Kadena Fiesta’s own topic details.");
        try
        {
            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = DatabasePath,
                Mode = SqliteOpenMode.ReadOnly,
                Pooling = false,
            }.ToString();
            using var conn = new SqliteConnection(connectionString);
            conn.Open();

            var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT name FROM pragma_table_info('festivals')";
                using var r = cmd.ExecuteReader();
                while (r.Read()) columns.Add(r.GetString(0));
            }
            if (!columns.Contains("name"))
                return Fallback(topic, "Fiestack’s database has no festivals table with a name column, so the slide uses Kadena Fiesta’s own topic details.");

            var select = WantedColumns.Where(columns.Contains).ToArray();
            var row = FindRow(conn, select, "name = $n COLLATE NOCASE", topic.Name)
                ?? FindRow(conn, select, "name LIKE '%' || $n || '%'", topic.Name);
            if (row == null)
                return Fallback(topic, $"“{topic.Name}” was not found in Fiestack, so the slide uses Kadena Fiesta’s own topic details.");
            return new ImportResult(BuildSlide(topic, row), true, $"Imported the Fiestack summary of {row["name"]} as a new slide.");
        }
        catch (SqliteException ex)
        {
            return Fallback(topic, $"Fiestack’s database could not be read ({ex.SqliteErrorCode}), so the slide uses Kadena Fiesta’s own topic details.");
        }
    }

    private static Dictionary<string, string>? FindRow(SqliteConnection conn, string[] columns, string where, string name)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = $"SELECT {string.Join(", ", columns.Select(c => "\"" + c + "\""))} FROM festivals WHERE {where} LIMIT 1";
        cmd.Parameters.AddWithValue("$n", name);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < columns.Length; i++) row[columns[i]] = r.IsDBNull(i) ? "" : Convert.ToString(r.GetValue(i)) ?? "";
        return row;
    }

    private static Slide BuildSlide(Topic topic, Dictionary<string, string> row)
    {
        string Get(string key) => row.TryGetValue(key, out var v) ? v.Trim() : "";
        var sb = new StringBuilder();
        var where = Get("city_province").Length > 0 ? Get("city_province") : Get("location");
        if (where.Length == 0) where = topic.Location;
        var region = Get("region").Length > 0 ? Get("region") : topic.Region;
        sb.AppendLine($"Where: {where} ({region})");
        var when = Get("date_text").Length > 0 ? Get("date_text") : Get("month");
        sb.AppendLine($"When: {(when.Length > 0 ? when : topic.DateText)}");
        if (Get("history").Length > 0) sb.AppendLine("History: " + Shorten(OneLine(Get("history")), 360));
        foreach (var h in SplitHighlights(Get("highlights")).Take(4)) sb.AppendLine(Shorten(h, 160));
        if (Get("why_celebrated").Length > 0) sb.AppendLine("Why: " + Shorten(OneLine(Get("why_celebrated")), 200));
        if (Get("verification_status").Length > 0) sb.AppendLine("Status: " + Shorten(OneLine(Get("verification_status")), 80));
        sb.Append("Source: Fiestack summary" + (Get("source").Length > 0 ? " · " + Shorten(OneLine(Get("source")), 120) : ""));
        return new Slide
        {
            Title = Shorten(Get("name").Length > 0 ? Get("name") : topic.Name, PresentationService.MaxTitle),
            BodyText = Shorten(sb.ToString(), PresentationService.MaxBody),
            Layout = SlideLayouts.Bullets,
        };
    }

    private static ImportResult Fallback(Topic topic, string message) => new(new Slide
    {
        Title = topic.Name,
        Layout = SlideLayouts.Bullets,
        BodyText = $"Where: {topic.Location} ({topic.Region})\nWhen: {topic.DateText}\nCategory: {topic.CategoryName}\nDetails pending verification (NCCA/TPB)",
    }, false, message);

    private static IEnumerable<string> SplitHighlights(string text)
    {
        foreach (var part in text.Replace("\r", "").Split(new[] { '\n', ';', '•' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var t = part.Trim().TrimStart('-', '*').Trim();
            if (t.Length > 0) yield return t;
        }
    }

    private static string OneLine(string s) => string.Join(" ", s.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()));

    private static string Shorten(string s, int max) => s.Length <= max ? s : s[..(max - 1)].TrimEnd() + "…";
}
