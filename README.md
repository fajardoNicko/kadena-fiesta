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
- Every one of the 42 topics comes with a researched Original deck of 6 to 10 slides: a title slide (name, "Location · Date" and the first photo when there is one), Overview, History (split over two slides when long), Highlights, one "In pictures" slide per photo, Why it is celebrated, When and where and Did you know?. The research text is kept as static data in `Data/FestivalData.cs` and the slides are built by `FestivalDecks.Build`, so the app reads nothing outside the repository at run time. Appendix A stays the main source for category, region, location and date.
- An existing database is upgraded at start-up (see `docs/ERD.md`). Originals that still hold the earlier seeded deck are replaced with the researched deck in place, and topics without an Original get one. Originals the admin has edited and all revised versions are never touched, and the upgrade is idempotent.
- Slides can keep a picture credit typed in the editor next to the picture path; bundled festival photos show no credit. It travels with the slide into revised copies and saved versions and stays when the slide text is edited. A credit typed in the editor is used only together with a newly uploaded picture.
- A topic has at most one Original (`version_type = ORIGINAL`, `version_no = 1`). Admin edits replace its slides in place. The Original is not locked after the admin enters it, so the admin can keep refining it. Existing revised copies and saved versions are never affected.
- A topic may have many revised versions per user (Appendix B leaves this open). Versions are numbered per user and topic, and earlier versions are never overwritten. Saving a version you reopened creates the next number, and `based_on_presentation_id` records where it came from.
- The unsaved working copy lives in server memory, keyed by user and topic. It survives sign-out but not an app restart, and saved versions are what persist. Undo/Redo history belongs to the working copy and is not saved.
- Users can view only their own saved versions. The admin can view anyone's.
- Viewing Originals needs no account. Revised copies need a signed-in account, so each saved version has an owner.
- The Original keeps at least one slide. A revised working copy may become empty, but you cannot save it while it is empty. A deck holds at most 60 slides, titles at most 120 characters and slide text at most 2,000 characters.
- Pictures must be JPG, PNG or WebP files of 2 MB or less. They are stored under `wwwroot/uploads`, and only paths under `/uploads/` or `/img/` are accepted.
- Fiestack's database is optional. When it is missing, importing still works by falling back to the topic's own fields, and the message says so.
- Export to .pptx was skipped (see Extras).

## Photos

Festival photos are bundled in `src/KadenaFiesta/wwwroot/img/festivals/`. Photo credits and source lists are not shown in the app.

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
| ![Photo slide](docs/screenshots/19-photo-slide.png) "In pictures" slide | |
