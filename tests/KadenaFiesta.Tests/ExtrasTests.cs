using KadenaFiesta.Domain;
using KadenaFiesta.Services;
using KadenaFiesta.Structures;
using Microsoft.Data.Sqlite;

namespace KadenaFiesta.Tests;

public sealed class SnapshotStackTests
{
    private static EditSnapshot Snap(string title)
    {
        var list = new SlideList();
        list.AddLast(new Slide { Title = title });
        return new EditSnapshot { Slides = list };
    }

    [Fact]
    public void Push_pop_peek_follow_lifo_order()
    {
        var stack = new SnapshotStack(5);
        Assert.True(stack.IsEmpty);
        Assert.Throws<InvalidOperationException>(() => stack.Pop());
        Assert.Throws<InvalidOperationException>(() => stack.Peek());
        stack.Push(Snap("a"));
        stack.Push(Snap("b"));
        stack.Push(Snap("c"));
        Assert.Equal(3, stack.Count);
        Assert.Equal("c", stack.Peek().Slides.Head!.Data.Title);
        Assert.Equal("c", stack.Pop().Slides.Head!.Data.Title);
        Assert.Equal("b", stack.Pop().Slides.Head!.Data.Title);
        Assert.Equal("a", stack.Pop().Slides.Head!.Data.Title);
        Assert.True(stack.IsEmpty);
    }

    [Fact]
    public void Capacity_drops_the_oldest_snapshot()
    {
        var stack = new SnapshotStack(3);
        foreach (var t in new[] { "1", "2", "3", "4", "5" }) stack.Push(Snap(t));
        Assert.Equal(3, stack.Count);
        Assert.Equal("5", stack.Pop().Slides.Head!.Data.Title);
        Assert.Equal("4", stack.Pop().Slides.Head!.Data.Title);
        Assert.Equal("3", stack.Pop().Slides.Head!.Data.Title);
        Assert.True(stack.IsEmpty);
        stack.Push(Snap("x"));
        stack.Clear();
        Assert.Equal(0, stack.Count);
    }
}

public sealed class UndoRedoTests : IDisposable
{
    private readonly TestDb _t = new(legacyDecks: true);
    public void Dispose() => _t.Dispose();

    private static string[] Titles(RevisionWorkspace w) => w.Slides.TraverseForward().Select(s => s.Title).ToArray();

    [Fact]
    public void Undo_and_redo_restore_deep_copied_snapshots()
    {
        var svc = _t.NewService();
        var editor = new RevisionEditor(svc, new WorkspaceStore());
        var user = _t.ActorFor("user");
        var topic = svc.Topics.Single(t => t.Name == "Sinulog");
        var w = editor.StartFromOriginal(user, topic.Id);
        var start = Titles(w);
        Assert.Throws<KadenaException>(() => editor.UndoLast(user, topic.Id));

        editor.Add(user, topic.Id, InsertWhere.End, 0, new Slide { Title = "Pit Señor!" });
        editor.Edit(user, topic.Id, 0, new Slide { Title = "Sinulog sa Sugbo" });
        editor.Move(user, topic.Id, 4, left: true);
        var afterAll = Titles(w);
        Assert.Equal(3, w.Undo.Count);

        editor.UndoLast(user, topic.Id);
        Assert.Equal(new[] { "Sinulog sa Sugbo", "Honoring the Santo Niño", "The Sinulog dance", "Highlights", "Pit Señor!" }, Titles(w));
        editor.UndoLast(user, topic.Id);
        editor.UndoLast(user, topic.Id);
        Assert.Equal(start, Titles(w));
        Assert.True(w.Undo.IsEmpty);
        Assert.Equal(3, w.Redo.Count);

        editor.RedoLast(user, topic.Id);
        editor.RedoLast(user, topic.Id);
        editor.RedoLast(user, topic.Id);
        Assert.Equal(afterAll, Titles(w));
        Assert.Throws<KadenaException>(() => editor.RedoLast(user, topic.Id));
        ListAssert.Integrity(w.Slides);

        editor.UndoLast(user, topic.Id);
        editor.Delete(user, topic.Id, 0);
        Assert.True(w.Redo.IsEmpty);

        Assert.Equal(start, svc.GetOriginal(topic.Id)!.Slides.TraverseForward().Select(s => s.Title).ToArray());
    }

    [Fact]
    public void Snapshots_do_not_alias_the_live_list()
    {
        var svc = _t.NewService();
        var editor = new RevisionEditor(svc, new WorkspaceStore());
        var user = _t.ActorFor("user");
        var topic = svc.Topics.Single(t => t.Name == "Pahiyas");
        var w = editor.StartFromOriginal(user, topic.Id);
        editor.Edit(user, topic.Id, 0, new Slide { Title = "Edited" });
        var snapshot = w.Undo.Peek();
        Assert.NotSame(snapshot.Slides.Head, w.Slides.Head);
        Assert.NotSame(snapshot.Slides.Head!.Data, w.Slides.Head!.Data);
        Assert.Equal("Pahiyas Festival", snapshot.Slides.Head.Data.Title);
    }

    [Fact]
    public void Reset_to_original_can_be_undone()
    {
        var svc = _t.NewService();
        var editor = new RevisionEditor(svc, new WorkspaceStore());
        var user = _t.ActorFor("user");
        var topic = svc.Topics.Single(t => t.Name == "Simbang Gabi");
        var w = editor.StartFromOriginal(user, topic.Id);
        editor.Delete(user, topic.Id, 0);
        editor.ResetToOriginal(user, topic.Id);
        Assert.Equal(4, w.Slides.Count);
        editor.UndoLast(user, topic.Id);
        Assert.Equal(3, w.Slides.Count);
    }
}

public sealed class FiestackImporterTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "kadena-fiestack-" + Guid.NewGuid().ToString("N"));
    private static readonly Topic Sinulog = new()
    {
        Id = 1, Name = "Sinulog", Location = "Cebu City", Region = "Region VII – Central Visayas", DateText = "3rd Sunday", Month = "January",
        CategoryName = "Religious / Patron Saint",
    };

    public FiestackImporterTests() => Directory.CreateDirectory(_dir);

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        try { Directory.Delete(_dir, true); } catch (IOException) { }
    }

    private string MakeDb(string createSql, string insertSql)
    {
        var path = Path.Combine(_dir, Guid.NewGuid().ToString("N") + ".db");
        using var conn = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path, Pooling = false }.ToString());
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = createSql + ";" + insertSql;
        cmd.ExecuteNonQuery();
        return path;
    }

    [Fact]
    public void Imports_summary_from_fiestack_festivals_table()
    {
        var path = MakeDb(
            "CREATE TABLE festivals (festival_id INTEGER PRIMARY KEY, name TEXT, city_province TEXT, date_text TEXT, history TEXT, highlights TEXT)",
            "INSERT INTO festivals (name, city_province, date_text, history, highlights) VALUES ('Sinulog', 'Cebu City, Cebu', 'Third Sunday of January', 'Honors the Santo Niño.', 'Street dancing\nFluvial procession')");
        var result = new FiestackImporter(path).Import(Sinulog);
        Assert.True(result.FromFiestack);
        Assert.Equal("Sinulog", result.Slide.Title);
        Assert.Contains("Where: Cebu City, Cebu", result.Slide.BodyText);
        Assert.Contains("When: Third Sunday of January", result.Slide.BodyText);
        Assert.Contains("Street dancing", result.Slide.BodyText);
        Assert.Contains("Source: Fiestack summary", result.Slide.BodyText);
        PresentationService.ValidateSlide(result.Slide);
        Assert.True(File.Exists(path));
    }

    [Fact]
    public void Matches_names_loosely_and_tolerates_missing_columns()
    {
        var path = MakeDb("CREATE TABLE festivals (name TEXT)", "INSERT INTO festivals (name) VALUES ('Sinulog Festival')");
        var result = new FiestackImporter(path).Import(Sinulog);
        Assert.True(result.FromFiestack);
        Assert.Equal("Sinulog Festival", result.Slide.Title);
        Assert.Contains("When: 3rd Sunday", result.Slide.BodyText);
    }

    [Fact]
    public void Falls_back_to_topic_fields_when_database_is_missing_or_unusable()
    {
        var missing = new FiestackImporter(Path.Combine(_dir, "nope.db")).Import(Sinulog);
        Assert.False(missing.FromFiestack);
        Assert.Contains("was not found", missing.Message);
        Assert.Contains("Where: Cebu City (Region VII – Central Visayas)", missing.Slide.BodyText);
        Assert.Contains("pending verification", missing.Slide.BodyText);

        var noTable = new FiestackImporter(MakeDb("CREATE TABLE other (x TEXT)", "SELECT 1")).Import(Sinulog);
        Assert.False(noTable.FromFiestack);
        Assert.Contains("no festivals table", noTable.Message);

        var noRow = new FiestackImporter(MakeDb("CREATE TABLE festivals (name TEXT)", "INSERT INTO festivals VALUES ('Panagbenga')")).Import(Sinulog);
        Assert.False(noRow.FromFiestack);
        Assert.Contains("was not found in Fiestack", noRow.Message);

        var junk = Path.Combine(_dir, "junk.db");
        File.WriteAllText(junk, "this is not a database file at all, just text padding padding padding padding padding padding padding");
        var bad = new FiestackImporter(junk).Import(Sinulog);
        Assert.False(bad.FromFiestack);
    }

    [Fact]
    public void Default_path_points_next_to_the_fiestack_app()
    {
        var importer = FiestackImporter.FromConfig(Path.Combine(_dir, "KadenaFiesta", "src", "KadenaFiesta"), null);
        Assert.Equal(Path.GetFullPath(Path.Combine(_dir, "Fiestack", "src", "Fiestack", "App_Data", "fiestack.db")), importer.DatabasePath);
    }
}
