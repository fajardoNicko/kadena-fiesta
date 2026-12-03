# Kadena Fiesta: database (kadena_fiesta.db)

```mermaid
erDiagram
    categories ||--o{ topics : groups
    topics ||--o{ presentations : "has Original / Revised"
    users ||--o{ presentations : "saved_by"
    presentations ||--o{ presentations : "based_on"
    presentations ||--o{ slides : contains
    slides |o--o| slides : "prev_slide_id / next_slide_id"
    topics ||--o{ topic_sources : "researched from"
    topics ||--o{ topic_photos : "illustrated by"

    categories {
        INTEGER category_id PK
        TEXT name UK
        TEXT icon
        INTEGER sort_order
        TEXT created_at
        TEXT updated_at
    }
    topics {
        INTEGER topic_id PK
        INTEGER category_id FK
        TEXT name UK
        TEXT location
        TEXT region
        TEXT month
        TEXT date_text
        INTEGER sort_order
        TEXT overview
        TEXT research_status "Sourced | Limited sources"
        TEXT status_note
        TEXT source_note
        INTEGER research_version
        TEXT created_at
        TEXT updated_at
    }
    users {
        INTEGER user_id PK
        TEXT username UK "COLLATE NOCASE"
        TEXT password_hash "BCrypt"
        TEXT role "ADMIN | USER"
        TEXT created_at
        TEXT updated_at
    }
    presentations {
        INTEGER presentation_id PK
        INTEGER topic_id FK
        TEXT version_type "ORIGINAL | REVISED"
        INTEGER version_no
        TEXT title
        INTEGER saved_by FK
        TEXT saved_at
        INTEGER based_on_presentation_id FK "nullable"
        TEXT source_note
        INTEGER seed_version "nullable, NULL once the admin edits"
        TEXT created_at
        TEXT updated_at
    }
    slides {
        INTEGER slide_id PK
        INTEGER presentation_id FK
        INTEGER position
        INTEGER prev_slide_id FK "nullable"
        INTEGER next_slide_id FK "nullable"
        TEXT title
        TEXT body_text
        TEXT image_path "nullable"
        TEXT image_credit "nullable"
        TEXT layout "title | bullets | image"
        TEXT created_at
        TEXT updated_at
    }
    topic_sources {
        INTEGER source_id PK
        INTEGER topic_id FK
        INTEGER position
        TEXT title
        TEXT publisher
        TEXT url
        TEXT created_at
        TEXT updated_at
    }
    topic_photos {
        INTEGER photo_id PK
        INTEGER topic_id FK
        INTEGER position
        TEXT file_path UK
        TEXT author
        TEXT license
        TEXT license_url
        TEXT file_page
        TEXT caption
        TEXT created_at
        TEXT updated_at
    }
```

## Tables

| Table | Purpose | Keys, constraints and indexes |
|---|---|---|
| `categories` | The 8 general categories from Appendix A.1, in display order, each with a Lucide icon name. | `name` unique |
| `topics` | The 42 festival topics (the same seed as Fiestack). Location, region and "when" text are copied exactly from Appendix A, and `month` follows A.3. `overview`, `research_status`, `status_note` and `source_note` come from the festival research; `research_version` lets the start-up upgrade refresh them once. | FK `category_id`; `name` unique; index `(category_id, sort_order)` |
| `users` | Accounts with BCrypt hashes (work factor 11) and a role. The `admin` and `user` accounts are seeded from configuration. Self-registered accounts are always `USER`. | `username` unique, case-insensitive; `role` CHECK |
| `presentations` | One row per deck version. Each topic has at most one `ORIGINAL` (partial unique index). `REVISED` rows are numbered per `(topic, saved_by)`. `saved_at` is the version timestamp. `based_on_presentation_id` records which Original or earlier version a revision came from. `source_note` holds the sourcing line shown under an Original (for seeded decks: status, number of sources and "Confirm details with NCCA or TPB before citing"). `seed_version` marks an Original that still holds the seeded deck; any admin edit sets it to NULL, so the upgrade never replaces edited decks. | FKs `topic_id`, `saved_by`, `based_on_presentation_id`; unique `(topic_id) WHERE ORIGINAL`; unique `(topic_id, saved_by, version_no) WHERE REVISED`; index `(saved_by, saved_at)` |
| `slides` | One row per node. `position` is the 1-based order, and `prev_slide_id`/`next_slide_id` mirror the node's `Prev`/`Next` pointers. They are rewritten together in one transaction on every save. `image_credit` keeps a photo's credit with the slide, so it is copied into revised copies and saved versions. | FK `presentation_id` ON DELETE CASCADE; self-FKs ON DELETE SET NULL; unique `(presentation_id, position)`; `layout` CHECK; index `(presentation_id, position)` |
| `topic_sources` | The sources behind each festival's content, in order (publisher, title, URL). | FK `topic_id` ON DELETE CASCADE; unique `(topic_id, position)` |
| `topic_photos` | Wikimedia Commons photos bundled under `wwwroot/img/festivals/`, with author, license, license URL, Commons file page and caption. Used by the slides, the home covers and the Credits page. | FK `topic_id` ON DELETE CASCADE; `file_path` unique; unique `(topic_id, position)` |

## Start-up upgrade

`KadenaDb.EnsureCreated` runs in one transaction: it creates missing tables, adds missing columns (`ALTER TABLE ... ADD COLUMN`), then `Seed.EnsureOriginals` stores the research for each topic (once per `research_version`) and checks each Original. A topic without an Original gets the researched deck. An Original is replaced in place (same `presentation_id`, so revisions keep their `based_on_presentation_id`) only when it is still exactly the old seeded deck (same slides and note as `LegacyDecks`) or carries an older `seed_version`. Originals the admin edited and all revised versions are left alone. Running it again changes nothing.

All timestamps are ISO text (`yyyy-MM-dd HH:mm:ss`). Every connection runs `PRAGMA foreign_keys = ON`, and all SQL is parameterized.
