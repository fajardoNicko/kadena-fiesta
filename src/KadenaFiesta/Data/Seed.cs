using KadenaFiesta.Domain;
using KadenaFiesta.Structures;
using Microsoft.Data.Sqlite;

namespace KadenaFiesta.Data;

public static class Seed
{
    public const string PendingVerification = "Content pending verification (NCCA/TPB)";

    public static readonly (string Name, string Icon)[] Categories =
    {
        ("Religious / Patron Saint", "church"),
        ("Harvest / Agricultural", "wheat"),
        ("Cultural / Indigenous", "feather"),
        ("Flower & Arts", "flower-2"),
        ("Historical / Commemorative", "landmark"),
        ("Special Event / Industry / Food", "utensils"),
        ("Holiday & Christmas", "star"),
        ("Islamic / Muslim", "moon-star"),
    };

    public static readonly (int Category, string Name, string Location, string Region, string Month, string When)[] Topics =
    {
        (0, "Sinulog", "Cebu City", "Region VII – Central Visayas", "January", "3rd Sunday"),
        (0, "Ati-Atihan", "Kalibo, Aklan", "Region VI – Western Visayas", "January", "January"),
        (0, "Dinagyang", "Iloilo City", "Region VI – Western Visayas", "January", "4th Sunday"),
        (0, "Feast of the Black Nazarene", "Quiapo, Manila", "NCR", "January", "Jan 9"),
        (0, "Moriones", "Marinduque", "MIMAROPA", "Movable", "Holy Week (Mar/Apr)"),
        (0, "Obando Fertility Rites", "Obando, Bulacan", "Region III – Central Luzon", "May", "May 17–19"),
        (0, "Peñafrancia", "Naga City, Camarines Sur", "Region V – Bicol", "September", "September"),
        (0, "Kabkaban", "Carcar City, Cebu", "Region VII – Central Visayas", "November", "Nov 25"),
        (0, "Hermosa Festival", "Zamboanga City", "Region IX – Zamboanga Peninsula", "October", "October"),
        (1, "Pahiyas", "Lucban, Quezon", "Region IV-A – CALABARZON", "May", "May 15"),
        (1, "Carabao Festival", "Pulilan, Bulacan", "Region III – Central Luzon", "May", "May 15"),
        (1, "Tinagba", "Iriga City, Camarines Sur", "Region V – Bicol", "February", "Feb 11"),
        (1, "Bonga", "Sibonga, Cebu", "Region VII – Central Visayas", "August", "Aug 9"),
        (1, "Ani-anihan", "Tabuelan, Cebu", "Region VII – Central Visayas", "June", "Jun 24"),
        (1, "Banayan", "Banaybanay, Davao Oriental", "Region XI – Davao Region", "October", "Oct 28"),
        (1, "Lanzones Festival", "Camiguin", "Region X – Northern Mindanao", "October", "October"),
        (2, "Kadayawan", "Davao City", "Region XI – Davao Region", "August", "August"),
        (2, "Kaamulan", "Malaybalay, Bukidnon", "Region X – Northern Mindanao", "February", "Feb–Mar"),
        (2, "T'nalak Festival", "South Cotabato", "Region XII – SOCCSKSARGEN", "July", "July"),
        (2, "Kamgbegu", "Lapuyan, Zamboanga del Sur", "Region IX – Zamboanga Peninsula", "October", "Oct 16"),
        (2, "Kalinga Festival", "Tabuk, Kalinga", "CAR (Cordillera)", "February", "Feb 14"),
        (2, "Dalit Festival", "Tangub City, Misamis Occ.", "Region X – Northern Mindanao", "September", "Sep 25"),
        (3, "Panagbenga", "Baguio City", "CAR (Cordillera)", "February", "February"),
        (3, "Bicol Arts Festival", "Legazpi City, Albay", "Region V – Bicol", "February", "February"),
        (3, "Philippine International Arts Festival", "Nationwide", "Nationwide", "February", "February"),
        (3, "International Bamboo Organ Festival", "Las Piñas City", "NCR", "February", "February"),
        (4, "Halaran", "Roxas City, Capiz", "Region VI – Western Visayas", "October", "1st week"),
        (4, "Sandugo", "Tagbilaran, Bohol", "Region VII – Central Visayas", "July", "July"),
        (4, "Hinugyaw", "Koronadal City", "Region XII – SOCCSKSARGEN", "Movable", "City anniversary (verify date)"),
        (5, "MassKara", "Bacolod City", "Region VI – Western Visayas", "October", "October"),
        (5, "Paraw Regatta", "Iloilo City – Guimaras", "Region VI – Western Visayas", "February", "3rd Sunday"),
        (5, "Taytay Hamaka", "Taytay, Rizal", "Region IV-A – CALABARZON", "February", "Feb 10–16"),
        (5, "Higantes Festival", "Angono, Rizal", "Region IV-A – CALABARZON", "November", "November"),
        (5, "Parada ng Lechon", "Balayan, Batangas", "Region IV-A – CALABARZON", "June", "Jun 24"),
        (5, "Tuna Festival", "General Santos City", "Region XII – SOCCSKSARGEN", "September", "September"),
        (6, "Giant Lantern Festival", "San Fernando, Pampanga", "Region III – Central Luzon", "December", "Before Christmas Eve"),
        (6, "Belenismo sa Tarlac", "Tarlac City", "Region III – Central Luzon", "December", "Dec–Jan"),
        (6, "Simbang Gabi", "Nationwide", "Nationwide", "December", "Dec 16–24"),
        (6, "UP Lantern Parade", "Quezon City", "NCR", "December", "December"),
        (7, "Eid'l Fitr", "Nationwide", "Nationwide", "Movable", "Moves yearly"),
        (7, "Eid'l Adha", "Nationwide", "Nationwide", "Movable", "Moves yearly"),
        (7, "Mawlid (Maulid un-Nabi)", "Nationwide", "Nationwide", "Movable", "Moves yearly"),
    };

    public static void Run(SqliteConnection conn, SqliteTransaction tx, long adminId, string now)
    {
        var categoryIds = new long[Categories.Length];
        for (int i = 0; i < Categories.Length; i++)
            categoryIds[i] = KadenaDb.Scalar<long>(conn, tx,
                "INSERT INTO categories (name, icon, sort_order, created_at, updated_at) VALUES ($n, $i, $o, $t, $t); SELECT last_insert_rowid();",
                ("$n", Categories[i].Name), ("$i", Categories[i].Icon), ("$o", i + 1), ("$t", now));

        var topicIds = new Dictionary<string, long>();
        for (int i = 0; i < Topics.Length; i++)
        {
            var t = Topics[i];
            topicIds[t.Name] = KadenaDb.Scalar<long>(conn, tx,
                """
                INSERT INTO topics (category_id, name, location, region, month, date_text, sort_order, created_at, updated_at)
                VALUES ($c, $n, $l, $r, $m, $d, $o, $t, $t); SELECT last_insert_rowid();
                """,
                ("$c", categoryIds[t.Category]), ("$n", t.Name), ("$l", t.Location), ("$r", t.Region), ("$m", t.Month), ("$d", t.When),
                ("$o", i + 1), ("$t", now));
        }

        EnsureOriginals(conn, tx, adminId, now);
    }

    public static UpgradeResult EnsureOriginals(SqliteConnection conn, SqliteTransaction tx, long adminId, string now)
    {
        var result = new UpgradeResult();
        foreach (var research in FestivalData.All)
        {
            long topicId = 0;
            string location = "", dateText = "";
            using (var cmd = KadenaDb.Command(conn, tx, "SELECT topic_id, location, date_text FROM topics WHERE name = $n", ("$n", research.Name)))
            using (var r = cmd.ExecuteReader())
                if (r.Read()) { topicId = r.GetInt64(0); location = r.GetString(1); dateText = r.GetString(2); }
            if (topicId == 0) continue;

            if (StoreResearch(conn, tx, topicId, research, now)) result.ResearchUpdated++;

            var list = new SlideList();
            foreach (var slide in FestivalDecks.Build(research, location, dateText)) list.AddLast(slide);

            long presentationId = 0;
            long? seedVersion = null;
            using (var cmd = KadenaDb.Command(conn, tx, "SELECT presentation_id, seed_version FROM presentations WHERE topic_id = $t AND version_type = 'ORIGINAL'", ("$t", topicId)))
            using (var r = cmd.ExecuteReader())
                if (r.Read()) { presentationId = r.GetInt64(0); seedVersion = r.IsDBNull(1) ? null : r.GetInt64(1); }

            if (presentationId == 0)
            {
                presentationId = KadenaDb.Scalar<long>(conn, tx,
                    """
                    INSERT INTO presentations (topic_id, version_type, version_no, title, saved_by, saved_at, based_on_presentation_id, source_note, seed_version, created_at, updated_at)
                    VALUES ($t, 'ORIGINAL', 1, $title, $u, $now, NULL, $note, $v, $now, $now); SELECT last_insert_rowid();
                    """,
                    ("$t", topicId), ("$title", research.Name), ("$u", adminId), ("$now", now), ("$note", research.DeckNote), ("$v", FestivalData.Version));
                SlideStore.Write(conn, tx, presentationId, list, now);
                result.Added++;
                continue;
            }

            bool untouchedSeed = seedVersion != null
                ? seedVersion < FestivalData.Version
                : IsLegacySeed(conn, tx, presentationId, research.Name);
            if (seedVersion == FestivalData.Version || !untouchedSeed)
            {
                if (seedVersion == null) result.KeptEdited++;
                continue;
            }
            KadenaDb.Exec(conn, tx,
                "UPDATE presentations SET title = $title, saved_by = $u, saved_at = $now, source_note = $note, seed_version = $v, updated_at = $now WHERE presentation_id = $id",
                ("$title", research.Name), ("$u", adminId), ("$now", now), ("$note", research.DeckNote), ("$v", FestivalData.Version), ("$id", presentationId));
            SlideStore.Write(conn, tx, presentationId, list, now);
            result.Replaced++;
        }
        return result;
    }

    public static bool IsLegacySeed(SqliteConnection conn, SqliteTransaction tx, long presentationId, string topicName)
    {
        var legacy = LegacyDecks.All.FirstOrDefault(d => d.Topic == topicName).Slides;
        if (legacy == null) return false;
        if (KadenaDb.Scalar<string>(conn, tx, "SELECT source_note FROM presentations WHERE presentation_id = $id", ("$id", presentationId)) != PendingVerification)
            return false;
        SlideList current;
        try { current = SlideStore.Read(conn, tx, presentationId); }
        catch (InvalidDataException) { return false; }
        var slides = current.TraverseForward();
        if (slides.Length != legacy.Length) return false;
        for (int i = 0; i < slides.Length; i++)
        {
            var (layout, title, body) = legacy[i];
            var s = slides[i];
            if (s.Layout != layout || s.Title != title || s.BodyText != body || s.ImagePath != null || s.ImageCredit != null) return false;
        }
        return true;
    }

    private static bool StoreResearch(SqliteConnection conn, SqliteTransaction tx, long topicId, FestivalResearch research, string now)
    {
        if (KadenaDb.Scalar<long>(conn, tx, "SELECT research_version FROM topics WHERE topic_id = $t", ("$t", topicId)) >= FestivalData.Version)
            return false;
        KadenaDb.Exec(conn, tx,
            """
            UPDATE topics SET overview = $o, research_status = $s, status_note = $sn, source_note = $note, research_version = $v, updated_at = $now
            WHERE topic_id = $t
            """,
            ("$o", research.Overview), ("$s", research.Status), ("$sn", research.StatusNote), ("$note", research.SourceNote),
            ("$v", FestivalData.Version), ("$now", now), ("$t", topicId));
        KadenaDb.Exec(conn, tx, "DELETE FROM topic_sources WHERE topic_id = $t", ("$t", topicId));
        KadenaDb.Exec(conn, tx, "DELETE FROM topic_photos WHERE topic_id = $t", ("$t", topicId));
        for (int i = 0; i < research.Sources.Length; i++)
        {
            var s = research.Sources[i];
            KadenaDb.Exec(conn, tx,
                """
                INSERT INTO topic_sources (topic_id, position, title, publisher, url, created_at, updated_at)
                VALUES ($t, $p, $title, $pub, $url, $now, $now)
                """,
                ("$t", topicId), ("$p", i + 1), ("$title", s.Title), ("$pub", s.Publisher), ("$url", s.Url), ("$now", now));
        }
        for (int i = 0; i < research.Photos.Length; i++)
        {
            var p = research.Photos[i];
            KadenaDb.Exec(conn, tx,
                """
                INSERT INTO topic_photos (topic_id, position, file_path, author, license, license_url, file_page, caption, created_at, updated_at)
                VALUES ($t, $p, $path, $a, $l, $lu, $fp, $c, $now, $now)
                """,
                ("$t", topicId), ("$p", i + 1), ("$path", p.Path), ("$a", p.Author), ("$l", p.License), ("$lu", p.LicenseUrl),
                ("$fp", p.FilePage), ("$c", p.Caption), ("$now", now));
        }
        return true;
    }
}

public sealed class UpgradeResult
{
    public int Added { get; set; }
    public int Replaced { get; set; }
    public int KeptEdited { get; set; }
    public int ResearchUpdated { get; set; }
}
