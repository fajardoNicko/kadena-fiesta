# Kadena Fiesta — database (kadena_fiesta.db)

```mermaid
erDiagram
    categories ||--o{ topics : groups
    topics ||--o{ presentations : "has Original / Revised"
    users ||--o{ presentations : "saved_by"
    presentations ||--o{ presentations : "based_on"
    presentations ||--o{ slides : contains
    slides |o--o| slides : "prev_slide_id / next_slide_id"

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
        TEXT layout "title | bullets | image"
        TEXT created_at
        TEXT updated_at
    }
```

## Tables

| Table | Purpose | Keys, constraints and indexes |
|---|---|---|
| `categories` | The 8 general categories from Appendix A.1, in display order, each with a Lucide icon name. | `name` unique |
| `topics` | The 42 festival topics (the same seed as Fiestack). Location, region and "when" text are copied exactly from Appendix A, and `month` follows A.3. | FK `category_id`; `name` unique; index `(category_id, sort_order)` |
| `users` | Accounts with BCrypt hashes (work factor 11) and a role. The `admin` and `user` accounts are seeded from configuration. Self-registered accounts are always `USER`. | `username` unique, case-insensitive; `role` CHECK |
| `presentations` | One row per deck version. Each topic has at most one `ORIGINAL` (partial unique index). `REVISED` rows are numbered per `(topic, saved_by)`. `saved_at` is the version timestamp. `based_on_presentation_id` records which Original or earlier version a revision came from. `source_note` holds "Content pending verification (NCCA/TPB)" for Originals. | FKs `topic_id`, `saved_by`, `based_on_presentation_id`; unique `(topic_id) WHERE ORIGINAL`; unique `(topic_id, saved_by, version_no) WHERE REVISED`; index `(saved_by, saved_at)` |
| `slides` | One row per node. `position` is the 1-based order, and `prev_slide_id`/`next_slide_id` mirror the node's `Prev`/`Next` pointers. They are rewritten together in one transaction on every save. | FK `presentation_id` ON DELETE CASCADE; self-FKs ON DELETE SET NULL; unique `(presentation_id, position)`; `layout` CHECK; index `(presentation_id, position)` |

All timestamps are ISO text (`yyyy-MM-dd HH:mm:ss`). Every connection runs `PRAGMA foreign_keys = ON`, and all SQL is parameterized.
