using KadenaFiesta.Domain;
using KadenaFiesta.Structures;
using Microsoft.Data.Sqlite;

namespace KadenaFiesta.Data;

public static class SlideStore
{
    public static void Write(SqliteConnection conn, SqliteTransaction tx, long presentationId, SlideList list, string now)
    {
        KadenaDb.Exec(conn, tx, "DELETE FROM slides WHERE presentation_id = $p", ("$p", presentationId));
        var ids = new long[list.Count];
        int position = 0;
        for (var node = list.Head; node != null; node = node.Next)
        {
            var s = node.Data;
            ids[position] = KadenaDb.Scalar<long>(conn, tx,
                """
                INSERT INTO slides (presentation_id, position, prev_slide_id, next_slide_id, title, body_text, image_path, image_credit, layout, created_at, updated_at)
                VALUES ($p, $pos, NULL, NULL, $title, $body, $img, $credit, $layout, $t, $t); SELECT last_insert_rowid();
                """,
                ("$p", presentationId), ("$pos", position + 1), ("$title", s.Title), ("$body", s.BodyText ?? ""),
                ("$img", string.IsNullOrWhiteSpace(s.ImagePath) ? null : s.ImagePath),
                ("$credit", string.IsNullOrWhiteSpace(s.ImagePath) || string.IsNullOrWhiteSpace(s.ImageCredit) ? null : s.ImageCredit), ("$layout", SlideLayouts.Normalize(s.Layout)), ("$t", now));
            position++;
        }
        for (int i = 0; i < ids.Length; i++)
        {
            KadenaDb.Exec(conn, tx, "UPDATE slides SET prev_slide_id = $prev, next_slide_id = $next WHERE slide_id = $id",
                ("$prev", i > 0 ? ids[i - 1] : null), ("$next", i < ids.Length - 1 ? ids[i + 1] : null), ("$id", ids[i]));
        }
        position = 0;
        for (var node = list.Head; node != null; node = node.Next) node.Data.Id = ids[position++];
    }

    public static SlideList Read(SqliteConnection conn, SqliteTransaction? tx, long presentationId)
    {
        var rows = new Dictionary<long, (int Position, long? Prev, long? Next, Slide Slide)>();
        using (var cmd = KadenaDb.Command(conn, tx,
            "SELECT slide_id, position, prev_slide_id, next_slide_id, title, body_text, image_path, layout, image_credit FROM slides WHERE presentation_id = $p ORDER BY position",
            ("$p", presentationId)))
        using (var r = cmd.ExecuteReader())
            while (r.Read())
            {
                long id = r.GetInt64(0);
                rows[id] = (r.GetInt32(1), r.IsDBNull(2) ? null : r.GetInt64(2), r.IsDBNull(3) ? null : r.GetInt64(3), new Slide
                {
                    Id = id,
                    Title = r.GetString(4),
                    BodyText = r.GetString(5),
                    ImagePath = r.IsDBNull(6) ? null : r.GetString(6),
                    Layout = SlideLayouts.Normalize(r.GetString(7)),
                    ImageCredit = r.IsDBNull(8) ? null : r.GetString(8),
                });
            }

        var list = new SlideList();
        if (rows.Count == 0) return list;

        long? headId = null;
        foreach (var (id, row) in rows)
            if (row.Prev == null)
            {
                if (headId != null) throw new InvalidDataException($"Presentation {presentationId} has more than one first slide.");
                headId = id;
            }
        if (headId == null) throw new InvalidDataException($"Presentation {presentationId} has no first slide (prev_slide_id is never empty).");

        long? previous = null;
        long? current = headId;
        int expectedPosition = 1;
        while (current != null)
        {
            if (!rows.TryGetValue(current.Value, out var row))
                throw new InvalidDataException($"Slide {current} is linked from presentation {presentationId} but belongs elsewhere.");
            if (row.Prev != previous)
                throw new InvalidDataException($"Slide {current} has prev_slide_id {row.Prev} but the chain came from {previous}.");
            if (row.Position != expectedPosition)
                throw new InvalidDataException($"Slide {current} has position {row.Position} but sits at link {expectedPosition}.");
            if (expectedPosition > rows.Count)
                throw new InvalidDataException($"Presentation {presentationId} has a cycle in its slide chain.");
            list.AddLast(row.Slide);
            previous = current;
            current = row.Next;
            expectedPosition++;
        }
        if (list.Count != rows.Count)
            throw new InvalidDataException($"Presentation {presentationId} has {rows.Count} slides but only {list.Count} are linked from the first slide.");
        return list;
    }
}
