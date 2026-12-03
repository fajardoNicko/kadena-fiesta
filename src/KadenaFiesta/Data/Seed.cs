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

    public static readonly (string Topic, (string Layout, string Title, string Body)[] Slides)[] Originals =
    {
        ("Giant Lantern Festival", new[]
        {
            (SlideLayouts.Title, "Giant Lantern Festival", "Ligligan Parul · City of San Fernando, Pampanga"),
            (SlideLayouts.Bullets, "Where and when", "- Held in the City of San Fernando, Pampanga\n- Takes place in December, before Christmas Eve\n- San Fernando is known as the \"Christmas Capital of the Philippines\""),
            (SlideLayouts.Bullets, "The giant parols", "- Barangays build giant lanterns lit by thousands of bulbs\n- Light patterns are switched by hand with a rotor, so the parol seems to dance\n- The lanterns compete in a night-time showcase"),
            (SlideLayouts.Bullets, "Why it matters", "- The parol recalls the Star of Bethlehem and is a Filipino symbol of Christmas\n- The festival honors the craft of Kapampangan lantern makers"),
        }),
        ("Simbang Gabi", new[]
        {
            (SlideLayouts.Title, "Simbang Gabi", "Nine dawn Masses before Christmas · Nationwide"),
            (SlideLayouts.Bullets, "Nine days of Mass", "- A series of nine Masses from December 16 to 24\n- Traditionally celebrated at dawn; evening anticipated Masses are also common\n- Also known as Misa de Gallo"),
            (SlideLayouts.Bullets, "After the Mass", "- Families share bibingka and puto bumbong sold outside churches\n- Completing all nine Masses is a cherished personal devotion"),
            (SlideLayouts.Bullets, "Roots", "- The practice dates back to the Spanish colonial period\n- It leads up to Christmas Eve and the Noche Buena meal"),
        }),
        ("Sinulog", new[]
        {
            (SlideLayouts.Title, "Sinulog", "Cebu City · Third Sunday of January"),
            (SlideLayouts.Bullets, "Honoring the Santo Niño", "- A religious and cultural festival in honor of the Santo Niño (Child Jesus)\n- The image is enshrined at the Basílica Minore del Santo Niño in Cebu City"),
            (SlideLayouts.Bullets, "The Sinulog dance", "- Dancers move two steps forward and one step back\n- The name is often linked to \"sulog\", the current of water"),
            (SlideLayouts.Bullets, "Highlights", "- Fluvial and foot processions\n- Grand street dancing parade with contingents in costume"),
        }),
        ("Pahiyas", new[]
        {
            (SlideLayouts.Title, "Pahiyas Festival", "Lucban, Quezon · May 15"),
            (SlideLayouts.Bullets, "A harvest thanksgiving", "- Held in honor of San Isidro Labrador, patron saint of farmers\n- Gives thanks for a bountiful harvest"),
            (SlideLayouts.Bullets, "Houses in full color", "- Homes are decorated with fruits, vegetables and farm produce\n- Kiping, leaf-shaped rice wafers, hang in bright colors"),
        }),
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

    public static int EnsureOriginals(SqliteConnection conn, SqliteTransaction tx, long adminId, string now)
    {
        int added = 0;
        foreach (var (topic, slides) in Originals.Concat(OriginalDecks.All))
        {
            long topicId = KadenaDb.Scalar<long>(conn, tx, "SELECT topic_id FROM topics WHERE name = $n", ("$n", topic));
            if (topicId == 0) continue;
            if (KadenaDb.Scalar<long>(conn, tx, "SELECT COUNT(*) FROM presentations WHERE topic_id = $t AND version_type = 'ORIGINAL'", ("$t", topicId)) > 0) continue;
            var list = new SlideList();
            foreach (var (layout, title, body) in slides) list.AddLast(new Slide { Layout = layout, Title = title, BodyText = body });
            long presentationId = KadenaDb.Scalar<long>(conn, tx,
                """
                INSERT INTO presentations (topic_id, version_type, version_no, title, saved_by, saved_at, based_on_presentation_id, source_note, created_at, updated_at)
                VALUES ($t, 'ORIGINAL', 1, $title, $u, $now, NULL, $note, $now, $now); SELECT last_insert_rowid();
                """,
                ("$t", topicId), ("$title", slides[0].Title), ("$u", adminId), ("$now", now), ("$note", PendingVerification));
            SlideStore.Write(conn, tx, presentationId, list, now);
            added++;
        }
        return added;
    }
}
