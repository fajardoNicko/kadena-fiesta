<p align="center"><img src="src/KadenaFiesta/wwwroot/img/logo.svg" alt="Kadena Fiesta logo" width="96" /></p>

# Kadena Fiesta

*Every slide, linked like a lantern chain.*

Kadena Fiesta is the presentation builder of **Handaan Suite**, a family of four Philippine festivity apps. An admin authors an **Original** slide deck for each festival topic. Users make a **Revised** copy, change it freely and save it as numbered versions, and the Original never changes. Every deck is a hand-written **doubly linked list** of slides. "Kadena" is Filipino for chain.

![Revised editor](docs/screenshots/03-revised-editor.png)

## Features by frame

| Frame | What it does |
|---|---|
| **A. Category and topic list** | The 8 categories and 42 festival topics from Appendix A (the same data Fiestack uses), shown as a collapsible festival index in the workspace and as a komiks table of contents (Talaan ng nilalaman) on the home page. |
| **B. ORIGINAL** (blue "Unang labas" header) | Read-only for users, with Previous/Next buttons, ←/→ keys and a "Slide 3 of 7" counter. An **admin** can create the Original, then add slides at the start, after the selected slide or at the end, and edit, delete or move them left and right. Each admin change is saved right away. A topic without an Original would show "The admin has not created the original yet" (every seeded topic has one). |
| **C. REVISED** (red "Bagong bersyon" header) | **Create revised copy** deep-copies the Original. Users can add slides (start, after the selected slide, end), edit, delete, move left/right, go Previous/Next, **Save revision** (each save is a new `Revised vN` with a timestamp), **Reset to Original**, **Undo/Redo**, **Import from Fiestack**, close the copy, and list or reopen earlier versions. |
| **D. Presentation workspace** | A 16:9 slide canvas with three layouts (title, bullets, picture and text) and optional picture uploads. A lantern-chain filmstrip shows komiks panels hanging from one string by parol clips, with the selected panel outlined in thick red. The workspace also has Original/Revised tabs and labels, and a full-screen **Present** mode. |
| **Accounts** | Sign in, USER self-registration and a My revisions page. Seeded `admin` (ADMIN) and `user` (USER). Roles are checked in the controller (`[Authorize(Roles = "ADMIN")]`) and again in the service (`RoleException`). |
| **How it works** | A small page that explains the linked list. A collapsible table shows a real Original chain with position, slide id and prev/next ids. |

### Extras
- **Present mode** (`/topic/{id}/present`) shows the slides from `TraverseForward()` one at a time. Keys: ←/→, Space, PageUp/PageDown, Home/End, `F` for full screen and Esc to exit.
- **Undo/Redo** uses two hand-written `SnapshotStack`s. Each one is a singly linked LIFO of deep-copied lists and holds up to 30 steps.
- **Import from Fiestack** opens a read-only connection to `Fiestack:DatabasePath` (default `../../../Fiestack/src/Fiestack/App_Data/fiestack.db`, relative to the content root). It reads the `festivals` columns through `pragma_table_info`, looks up the festival by name (exact match first, then `LIKE`) and builds a slide from `city_province`, `date_text`, `history`, `highlights`, `why_celebrated`, `source` and `verification_status`. If the file, table or row is missing, the slide uses the topic's own seeded fields instead and a message explains why.
- **Export to .pptx** is not implemented. Building it would need the Open XML SDK or a hand-built OOXML package, which goes beyond the allowed dependencies. Present mode is the way to show a deck.

## The data structure

`SlideNode` holds `Data` (a `Slide`), `Next` and `Prev`. `SlideList` keeps `Head`, `Tail` and `Count` and implements `AddFirst`, `AddLast`, `InsertAfter`, `InsertBefore`, `Remove`, `Edit`, `MoveLeft`, `MoveRight`, `TraverseForward`, `TraverseBackward`, `NodeAt`, `IndexOf`, `DeepCopy` and `FindIntegrityProblem`. The app does not use `LinkedList<T>`, `Stack<T>` or `List<T>` for slides.

```csharp
public Slide Remove(SlideNode node)
{
    EnsureOwned(node);
    if (node.Prev != null) node.Prev.Next = node.Next; else Head = node.Next;
    if (node.Next != null) node.Next.Prev = node.Prev; else Tail = node.Prev;
    node.Next = null;
    node.Prev = null;
    node.Owner = null;
    Count--;
    return node.Data;
}

public SlideList DeepCopy()
{
    var copy = new SlideList();
    for (var cur = Head; cur != null; cur = cur.Next) copy.AddLast(cur.Data.Clone());
    return copy;
}
```

See [docs/DATA_STRUCTURE.md](docs/DATA_STRUCTURE.md) for every operation, its complexity, how it connects to SQLite, and a walkthrough.

## Tech stack
- C# / .NET 8, ASP.NET Core MVC with Razor views, plain CSS and JavaScript (no Bootstrap, no jQuery)
- SQLite through `Microsoft.Data.Sqlite` 8.0.11 with parameterized SQL, `PRAGMA foreign_keys = ON` and transactions
- `BCrypt.Net-Next` 4.0.3 for password hashing, cookie authentication with roles, and antiforgery on every POST
- Komiks design system in `wwwroot/css/komiks.css`: vintage Filipino komiks and teatro billing posters. Pulp cream `#F4E9CF`, ink `#161616`, komiks red `#E2352B`, yellow `#F7C531` and blue `#2457C5`, with halftone dot screens, thick ink outlines, hard offset shadows, caption boxes, speech balloons and starburst shapes, all drawn in CSS and SVG. Bangers for headlines, Chivo for text (both bundled in `wwwroot/fonts`), Lucide icons
- xUnit tests

## Run it

```bash
dotnet run --project src/KadenaFiesta
```

Open **http://localhost:5103**.

| Account | Password | Role |
|---|---|---|
| `admin` | `Handaan@2026` | ADMIN, can author Originals |
| `user` | `Handaan@2026` | USER |

You can change both accounts with `Admin:Username`, `Admin:DefaultPassword`, `DemoUser:Username` and `DemoUser:DefaultPassword` in `appsettings.json` or through environment variables. New sign-ups always get the USER role.

**Database:** `src/KadenaFiesta/App_Data/kadena_fiesta.db`. The app creates and seeds it on first run. You can override the location with `Database:Path` or the `Database__Path` environment variable. Uploaded slide pictures go to `src/KadenaFiesta/wwwroot/uploads/`.

## Tests

```bash
dotnet test
```

61 xUnit tests cover traversal, insertion and deletion at every position, pointer integrity, deep-copy independence, the Original staying unchanged, persistence across restarts, role enforcement, undo/redo and the Fiestack importer. An HTTP smoke script also ran 57 checks against the running app. See [docs/TESTING.md](docs/TESTING.md).

## Project structure

```
KadenaFiesta.sln
src/KadenaFiesta/
  Structures/        SlideNode, SlideList (doubly linked list), SnapshotStack (undo/redo)
  Domain/            Slide, Topic, Category, PresentationInfo, roles
  Data/              KadenaDb (schema, upgrade), Seed (Appendix A + deck upgrade), FestivalData (research), FestivalResearch (deck builder), LegacyDecks, SlideStore
  Services/          PresentationService (+ OriginalAuthoring), RevisionEditor + WorkspaceStore, UserAccounts, FiestackImporter
  Controllers/       Workspace (frames A-D, present), Original (admin), Account
  Views/             Workspace/*, Account/Form, Shared/_Layout, _Sidebar, _Slide, _Filmstrip, _SlideForms
  wwwroot/           css/komiks.css, css/fonts.css, fonts/, js/site.js, js/present.js, img/logo.svg, img/festivals/ (Commons photos)
tests/KadenaFiesta.Tests/
docs/                DATA_STRUCTURE.md, ERD.md, TESTING.md, screenshots/
```

## Assumptions

**Design note:** the guideline suggests one shared "Pasko sa Gabi" palette and font pair for all four apps. At the client's request, each Handaan Suite app now has its own visual identity instead (Fiestack: fiesta street poster, Kadena Fiesta: komiks and teatro poster, Bodega Buena and Pila Buena: sari-sari and palengke signage). The required data structures, features and database rules are unchanged.
- Topics are the 42 Appendix A festivals with their category, region, location and "when" text copied exactly. A `month` column holds the month from A.3, and `Movable` is used for Moriones, Hinugyaw and the three Islamic observances.
- Every one of the 42 topics comes with a researched Original deck of 7 to 11 slides: a title slide (name, "Location · Date" and the first photo when there is one), Overview, History (split over two slides when long), Highlights, one "In pictures" slide per photo with caption and credit, Why it is celebrated, When and where, Did you know? and Sources. The Sources slide lists each source (publisher and title), the status ("Sourced", or "Limited sources" with a one-line reason), a short source note where sources disagree, and "Confirm details with NCCA or TPB before citing." The research text is kept as static data in `Data/FestivalData.cs` and the slides are built by `FestivalDecks.Build`, so the app reads nothing outside the repository at run time. Appendix A stays the main source for category, region, location and date.
- An existing database is upgraded at start-up (see `docs/ERD.md`). Originals that still hold the earlier seeded deck are replaced with the researched deck in place, and topics without an Original get one. Originals the admin has edited and all revised versions are never touched, and the upgrade is idempotent.
- Slides keep a picture credit next to the picture path. It travels with the slide into revised copies and saved versions and stays when the slide text is edited. A credit typed in the editor is used only together with a newly uploaded picture.
- A topic has at most one Original (`version_type = ORIGINAL`, `version_no = 1`). Admin edits replace its slides in place. The Original is not locked after the admin enters it, so the admin can keep refining it. Existing revised copies and saved versions are never affected.
- A topic may have many revised versions per user (Appendix B leaves this open). Versions are numbered per user and topic, and earlier versions are never overwritten. Saving a version you reopened creates the next number, and `based_on_presentation_id` records where it came from.
- The unsaved working copy lives in server memory, keyed by user and topic. It survives sign-out but not an app restart, and saved versions are what persist. Undo/Redo history belongs to the working copy and is not saved.
- Users can view only their own saved versions. The admin can view anyone's.
- Viewing Originals needs no account. Revised copies need a signed-in account, so each saved version has an owner.
- The Original keeps at least one slide. A revised working copy may become empty, but you cannot save it while it is empty. A deck holds at most 60 slides, titles at most 120 characters and slide text at most 2,000 characters.
- Pictures must be JPG, PNG or WebP files of 2 MB or less. They are stored under `wwwroot/uploads`, and only paths under `/uploads/` or `/img/` are accepted.
- Fiestack's database is optional. When it is missing, importing still works by falling back to the topic's own fields, and the message says so.
- Export to .pptx was skipped (see Extras).

## Photo credits

Festival photos come from Wikimedia Commons and are bundled under `src/KadenaFiesta/wwwroot/img/festivals/`. Every slide that shows a photo carries the credit "Photo: author, license via Wikimedia Commons", linked to the license and the Commons file page, and the **Credits** page (`/credits`, linked from the footer) lists every photo. Festivals without a photo keep the drawn parol illustration.

| Festival | Photo | Author | License | File page |
|---|---|---|---|---|
| Sinulog | A contingent in costume at the Sinulog street dance, Cebu City (2023). | Jumelito Capilot | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0) | [sinulog-1.jpg](https://commons.wikimedia.org/wiki/File:Sinulog_Festival_(2023)_contingents_in_street_dance_01.jpg) |
| Sinulog | Dancers at the Sinulog Festival in Cebu City. | Victor D. Kintanar | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0) | [sinulog-2.jpg](https://commons.wikimedia.org/wiki/File:Sinulog_Festival_Dancers_5.jpg) |
| Ati-Atihan | Dancers at the Kalibo Ati-Atihan Festival. | Elisolidum | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0) | [ati-atihan-1.jpg](https://commons.wikimedia.org/wiki/File:Dancers_Kalibo_Ati-Atihan_Festival,_Philippines.jpg) |
| Ati-Atihan | Festival-goers in costume at the Kalibo Ati-Atihan Festival. | Elisolidum | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0) | [ati-atihan-2.jpg](https://commons.wikimedia.org/wiki/File:Festival-Goers_at_the_Kalibo_Ati-Atihan_Festival,_Philippines.jpg) |
| Dinagyang | An Ati dancer-warrior performing at the Dinagyang Festival in Iloilo City. | Bernardo 'Berniemack' Arellano III | [CC BY 3.0](https://creativecommons.org/licenses/by/3.0) | [dinagyang-1.jpg](https://commons.wikimedia.org/wiki/File:Dinagyang_Festival_Warrior.jpg) |
| Dinagyang | Performers at the Dinagyang Festival in Iloilo City (2026). | Gelo Yap | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0) | [dinagyang-2.jpg](https://commons.wikimedia.org/wiki/File:Dinagyang_2k26_-_13.jpg) |
| Feast of the Black Nazarene | Devotees during the Traslacion of the Black Nazarene in Manila (2019). | Glendale Lapastora's Pictures (Official) from Pasay City, Philippines | [CC BY-SA 2.0](https://creativecommons.org/licenses/by-sa/2.0) | [feast-of-the-black-nazarene-1.jpg](https://commons.wikimedia.org/wiki/File:054_Black_Nazarene_Main_Traslacion_2019_1_(49389261676).jpg) |
| Feast of the Black Nazarene | The Traslacion procession of the Black Nazarene in Manila (2019). | Glendale Lapastora's Pictures (Official) from Pasay City, Philippines | [CC BY-SA 2.0](https://creativecommons.org/licenses/by-sa/2.0) | [feast-of-the-black-nazarene-2.jpg](https://commons.wikimedia.org/wiki/File:057_Black_Nazarene_Main_Traslacion_2019_1_(49389462427).jpg) |
| Moriones | A Morion participant in the Moriones Lenten Rites, Marinduque. | EMMAN A. FORONDA | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0) | [moriones-1.jpg](https://commons.wikimedia.org/wiki/File:Moriones_Longinus.jpg) |
| Moriones | Moriones walking in the Lenten rites, Marinduque. | EMMAN A. FORONDA | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0) | [moriones-2.jpg](https://commons.wikimedia.org/wiki/File:The_Moriones_Walk.jpg) |
| Hermosa Festival | Street dancers at the Zamboanga Hermosa Festival. | Zamboanga Tourism | [CC0](http://creativecommons.org/publicdomain/zero/1.0/deed.en) | [hermosa-festival-1.jpg](https://commons.wikimedia.org/wiki/File:Street_dancers_performing_at_the_Zamboanga_Hermosa_Festival_in_Zamboanga_City,_Philippines.jpg) |
| Pahiyas | Higantes (giant puppets) in the Pahiyas parade, Lucban, May 15, 2026. | Magicsdcar | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0) | [pahiyas-1.jpg](https://commons.wikimedia.org/wiki/File:Pahiyas_Festival_Lucban,_Quezon_May_15_2026_Parade_Higantes.jpg) |
| Pahiyas | Pahiyas Festival in Lucban at night, May 15, 2026. | Magicsdcar | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0) | [pahiyas-2.jpg](https://commons.wikimedia.org/wiki/File:Pahiyas_Festival_Lucban,_Quezon_May_15_2026_Night.jpg) |
| Carabao Festival | Carabaos in the Kneeling Carabao Festival in the poblacion of Pulilan (May 14, 2026). | P1898 | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0) | [carabao-festival-1.jpg](https://commons.wikimedia.org/wiki/File:Kneeling_Carabao_Festival_Pulilan_May_14_2026_Poblacion_02.jpg) |
| Carabao Festival | Carabaos at the Kneeling Carabao Festival, Pulilan (May 14, 2026). | P1898 | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0) | [carabao-festival-2.jpg](https://commons.wikimedia.org/wiki/File:Kneeling_Carabao_Festival_Pulilan_May_14_2026_Poblacion_03.jpg) |
| Tinagba | Tinagba Festival, Iriga City. | Ralff Nestor Nacor | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0) | [tinagba-1.jpg](https://commons.wikimedia.org/wiki/File:Tinagba_Festival_2025,_Iriga_City,_Cam_Sur,_May_2025.jpg) |
| Lanzones Festival | Lanzones Festival celebration in Camiguin. | Theglennpalacio | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [lanzones-festival-1.jpg](https://commons.wikimedia.org/wiki/File:Lanzones_Festival_-_Camiguin.jpg) |
| Kadayawan | Street dancing (Indak-Indak sa Kadalanan) at the Kadayawan Festival. | Fpj455 | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [kadayawan-1.jpg](https://commons.wikimedia.org/wiki/File:Indak_Boy_Kadayawan_Festival_1.jpg) |
| Kadayawan | A parade performer in a crab-inspired costume at the 2026 Kadayawan Festival. | AWikiPepediaAccount | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [kadayawan-2.png](https://commons.wikimedia.org/wiki/File:Kadayawan_Festival_2026_Parade_Performer_Wearing_Crab-inspired_Costume.png) |
| Kaamulan | Kaamulan Festival in Malaybalay, Bukidnon, 2016. | Constantine Agustin | [CC BY-SA 2.0](https://creativecommons.org/licenses/by-sa/2.0/) | [kaamulan-1.jpg](https://commons.wikimedia.org/wiki/File:Kaamulan_Festival_2016.jpg) |
| Kaamulan | A tableau presentation at the Kaamulan Festival. | Theglennpalacio | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [kaamulan-2.jpg](https://commons.wikimedia.org/wiki/File:Kaamulan_Festival_-_Tableau_Presentation.jpg) |
| T'nalak Festival | T'boli dancers in the street dancing competition at the T'nalak Festival, Koronadal. | mark navales | [CC BY 2.0](https://creativecommons.org/licenses/by/2.0/) | [t-nalak-festival-1.jpg](https://commons.wikimedia.org/wiki/File:T%27nalak_Festival_T%27boli.jpg) |
| T'nalak Festival | T'nalak Festival 2015 in Koronadal City, South Cotabato. | Constantine Agustin | [CC BY-SA 2.0](https://creativecommons.org/licenses/by-sa/2.0/) | [t-nalak-festival-2.jpg](https://commons.wikimedia.org/wiki/File:T%27nalak_Festival_2015_Koronadal_City,_South_Cotabato_(4).jpg) |
| Kalinga Festival | Fashion show at the Bodong Kalinga Festival. | Jophel Botero Ybiosa | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [kalinga-festival-1.jpg](https://commons.wikimedia.org/wiki/File:FASHION_OF_BODONG_KALINGA_FESTIVAL.jpg) |
| Dalit Festival | Dalit Festival in Tangub City, Misamis Occidental. | Theglennpalacio | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [dalit-festival-1.jpg](https://commons.wikimedia.org/wiki/File:Dalit_Festival.jpg) |
| Panagbenga | Float parade at the 2024 Panagbenga Festival. | Valelo Aldrich | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [panagbenga-1.jpg](https://commons.wikimedia.org/wiki/File:Panagbenga_2024.jpg) |
| Panagbenga | Panagbenga Festival, Baguio City. | Markadan | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [panagbenga-2.jpg](https://commons.wikimedia.org/wiki/File:Panagbenga_10.jpg) |
| Halaran | Sinadya sa Halaran beauty pageant in Roxas City, December 5, 2010. | Phantomsea2005 | [Public domain](https://creativecommons.org/publicdomain/mark/1.0/) | [halaran-1.jpg](https://commons.wikimedia.org/wiki/File:Roxas_sinadya_sa_halaran_beauty_pageant.jpg) |
| Sandugo | Sandugo sa Bohol Festival street celebration. | Mhlayson | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [sandugo-2.jpg](https://commons.wikimedia.org/wiki/File:Sandugo_sa_Bohol_Festival_2.jpg) |
| Hinugyaw | Performers at the Hinugyaw Festival in Koronadal City (per the file description) | Ceeeejay2727 | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [hinugyaw-1.jpg](https://commons.wikimedia.org/wiki/File:Rhythm_of_Living_Tradition.jpg) |
| MassKara | MassKara Festival in Bacolod City, October 2022 | Adicolmenares01 | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [masskara-1.jpg](https://commons.wikimedia.org/wiki/File:Bacolod_City_Masskara_Festival_2022.jpg) |
| MassKara | MassKara Festival, the Festival of Smiles, in Bacolod City | Mhlayson | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [masskara-2.jpg](https://commons.wikimedia.org/wiki/File:Masskara_Festival_in_Bacolod_(1).jpg) |
| Paraw Regatta | Sinamba sa Regatta, the cultural segment of the Iloilo-Guimaras Paraw Regatta Festival | Mhlayson | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [paraw-regatta-1.jpg](https://commons.wikimedia.org/wiki/File:Sinamba_sa_Regatta_of_Paraw.jpg) |
| Paraw Regatta | A paraw entry in the Paraw Regatta, Iloilo Strait | Renz0903 | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [paraw-regatta-2.jpg](https://commons.wikimedia.org/wiki/File:ParawRegatta_entryNo.3.jpg) |
| Taytay Hamaka | Rizal Avenue, Taytay, during the Hamaka Festival parade, February 18, 2023 | Patrickroque01 | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [taytay-hamaka-1.jpg](https://commons.wikimedia.org/wiki/File:Taytay_Rizal_Avenue,_Hamaka_Festival_Parade_(Taytay,_Rizal;_02-18-2023).jpg) |
| Higantes Festival | Higantes of Angono, Rizal | Ralff Nestor Nacor | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [higantes-festival-1.jpg](https://commons.wikimedia.org/wiki/File:Higantes_of_Angono,_Rizal.jpg) |
| Higantes Festival | Crowds gather under decorations as papier-mache giants parade in Angono | Emman Asuncion Foronda | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [higantes-festival-2.jpg](https://commons.wikimedia.org/wiki/File:The_Colorful_Spirit_of_Higantes_Festival.jpg) |
| Giant Lantern Festival | Giant lanterns at the 2012 Ligligan Parul, San Fernando, Pampanga | Ramon FVelasquez | [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/) | [giant-lantern-festival-1.jpg](https://commons.wikimedia.org/wiki/File:WV_banner_San_Fernando_Pampanga_giant_Christmas_lanterns.JPG) |
| Giant Lantern Festival | Giant lantern at the 2012 Giant Lantern Festival | Ramon FVelasquez | [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/) | [giant-lantern-festival-2.jpg](https://commons.wikimedia.org/wiki/File:GLFjf1503_02.JPG) |
| Simbang Gabi | Faithful heading to Baclaran Church, Parañaque, at dawn on December 16, 2018 for Simbang Gabi | Avito C. Dalan for the Philippine News Agency | [Public domain (PD-PhilippinesGov)](https://commons.wikimedia.org/wiki/Template:PD-PhilippinesGov/en) | [simbang-gabi-1.jpg](https://commons.wikimedia.org/wiki/File:Simbang_Gabi_Baclaran_Church_Dec_16_2018.jpg) |
| Simbang Gabi | Simbang Gabi at the Manila Cathedral, December 20, 2024 | LMP 2001 | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [simbang-gabi-2.jpg](https://commons.wikimedia.org/wiki/File:Manila_Cathedral_Simbang_Gabi_2024-12-20.jpg) |
| UP Lantern Parade | UP Lantern Parade, December 17, 2025 | Kej Andrés (Ryomaandres) | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [up-lantern-parade-1.jpg](https://commons.wikimedia.org/wiki/File:UP_Lantern_Parade_1.jpg) |
| UP Lantern Parade | Lantern at the UP Lantern Parade, December 17, 2025 | Kej Andrés (Ryomaandres) | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [up-lantern-parade-2.jpg](https://commons.wikimedia.org/wiki/File:UP_Lantern_Parade_5.jpg) |
| Eid'l Fitr | Eid al-Fitr celebration in the Philippines (per the file description; photo dated April 2023) | FroyR | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) | [eid-l-fitr-1.jpg](https://commons.wikimedia.org/wiki/File:Eid_Al_Fitr.jpg) |
| Eid'l Adha | Muslims at prayer during Eid al-Adha, Cebu Province, May 27, 2026 | LadyPinayForever | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) | [eid-l-adha-1.jpg](https://commons.wikimedia.org/wiki/File:Eid_al-Adha_in_Cebu_Province_04.jpg) |
| Eid'l Adha | Women celebrating Eid al-Adha, Cebu Province, May 27, 2026 | LadyPinayForever | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) | [eid-l-adha-2.jpg](https://commons.wikimedia.org/wiki/File:Eid_al-Adha_in_Cebu_Province_05.jpg) |

## Screenshots

| | |
|---|---|
| ![Home](docs/screenshots/01-home.png) Home: billing poster, komiks covers and table of contents | ![Original](docs/screenshots/02-original.png) Original, read-only |
| ![Revised editor](docs/screenshots/03-revised-editor.png) Revised editor | ![Present](docs/screenshots/04-present-mode.png) Present mode |
| ![Admin](docs/screenshots/05-admin-original.png) Admin editing the Original | ![Start](docs/screenshots/06-start-revised.png) Revised tab before a copy exists |
| ![How it works](docs/screenshots/07-how-it-works.png) How it works | ![My revisions](docs/screenshots/08-my-revisions.png) My revisions |
| ![Mobile](docs/screenshots/09-mobile-original.png) Phone width, Original | ![Sign in](docs/screenshots/10-sign-in.png) Sign in |
| ![Mobile editor](docs/screenshots/11-mobile-revised.png) Phone width, Revised editor | ![Mobile home](docs/screenshots/12-mobile-home.png) Phone width, home |
| ![Not found](docs/screenshots/13-not-found.png) Not found page | ![Copy menu](docs/screenshots/14-revised-menu.png) Reset and Close in the copy menu |
| ![No revisions](docs/screenshots/15-no-revisions.png) My revisions, empty | ![Mobile present](docs/screenshots/16-mobile-present.png) Phone width, Present mode |
| ![Credits](docs/screenshots/17-credits.png) Photo credits page | ![Mobile credits](docs/screenshots/18-mobile-credits.png) Phone width, photo credits |
| ![Photo slide](docs/screenshots/19-photo-slide.png) "In pictures" slide with caption and credit | |
