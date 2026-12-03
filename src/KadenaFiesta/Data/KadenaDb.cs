using KadenaFiesta.Domain;
using Microsoft.Data.Sqlite;

namespace KadenaFiesta.Data;

public sealed class SeedAccounts
{
    public string AdminUsername { get; init; } = "admin";
    public string AdminPassword { get; init; } = "Handaan@2026";
    public string UserUsername { get; init; } = "user";
    public string UserPassword { get; init; } = "Handaan@2026";
}

public sealed class KadenaDb
{
    public const int BcryptWorkFactor = 11;
    public string DatabasePath { get; }
    private readonly string _connectionString;

    public KadenaDb(string databasePath)
    {
        DatabasePath = Path.GetFullPath(databasePath);
        Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath)!);
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Cache = SqliteCacheMode.Private,
            Pooling = false,
        }.ToString();
    }

    public SqliteConnection Open()
    {
        var conn = new SqliteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON; PRAGMA journal_mode = WAL; PRAGMA busy_timeout = 5000;";
        cmd.ExecuteNonQuery();
        return conn;
    }

    public static string Now() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    public void EnsureCreated(SeedAccounts accounts)
    {
        using var conn = Open();
        using var tx = conn.BeginTransaction();
        Exec(conn, tx, Schema);
        Migrate(conn, tx);
        var now = Now();
        if (Scalar<long>(conn, tx, "SELECT COUNT(*) FROM users WHERE role = 'ADMIN'") == 0)
            InsertUser(conn, tx, accounts.AdminUsername, accounts.AdminPassword, Roles.Admin, now);
        if (!string.IsNullOrWhiteSpace(accounts.UserUsername)
            && Scalar<long>(conn, tx, "SELECT COUNT(*) FROM users WHERE username = $u", ("$u", accounts.UserUsername.Trim())) == 0)
            InsertUser(conn, tx, accounts.UserUsername, accounts.UserPassword, Roles.User, now);
        if (Scalar<long>(conn, tx, "SELECT COUNT(*) FROM categories") == 0)
        {
            long adminId = Scalar<long>(conn, tx, "SELECT user_id FROM users WHERE role = 'ADMIN' ORDER BY user_id LIMIT 1");
            Seed.Run(conn, tx, adminId, now);
        }
        else
        {
            long adminId = Scalar<long>(conn, tx, "SELECT user_id FROM users WHERE role = 'ADMIN' ORDER BY user_id LIMIT 1");
            Seed.EnsureOriginals(conn, tx, adminId, now);
        }
        tx.Commit();
    }

    private static readonly (string Table, string Column, string Definition)[] AddedColumns =
    {
        ("topics", "overview", "TEXT NOT NULL DEFAULT ''"),
        ("topics", "research_status", "TEXT NOT NULL DEFAULT ''"),
        ("topics", "status_note", "TEXT NOT NULL DEFAULT ''"),
        ("topics", "source_note", "TEXT NOT NULL DEFAULT ''"),
        ("topics", "research_version", "INTEGER NOT NULL DEFAULT 0"),
        ("presentations", "seed_version", "INTEGER NULL"),
        ("slides", "image_credit", "TEXT NULL"),
    };

    private static void Migrate(SqliteConnection conn, SqliteTransaction tx)
    {
        foreach (var (table, column, definition) in AddedColumns)
        {
            if (Scalar<long>(conn, tx, "SELECT COUNT(*) FROM pragma_table_info($t) WHERE name = $c", ("$t", table), ("$c", column)) > 0) continue;
            Exec(conn, tx, $"ALTER TABLE {table} ADD COLUMN {column} {definition}");
        }
    }

    public static long InsertUser(SqliteConnection conn, SqliteTransaction? tx, string username, string password, string role, string now) =>
        Scalar<long>(conn, tx,
            "INSERT INTO users (username, password_hash, role, created_at, updated_at) VALUES ($u, $h, $r, $n, $n); SELECT last_insert_rowid();",
            ("$u", username.Trim()), ("$h", BCrypt.Net.BCrypt.HashPassword(password, workFactor: BcryptWorkFactor)), ("$r", role), ("$n", now));

    public static int Exec(SqliteConnection conn, SqliteTransaction? tx, string sql, params (string name, object? value)[] args)
    {
        using var cmd = Command(conn, tx, sql, args);
        return cmd.ExecuteNonQuery();
    }

    public static T Scalar<T>(SqliteConnection conn, SqliteTransaction? tx, string sql, params (string name, object? value)[] args)
    {
        using var cmd = Command(conn, tx, sql, args);
        var result = cmd.ExecuteScalar();
        if (result is null || result is DBNull) return default!;
        return (T)Convert.ChangeType(result, typeof(T));
    }

    public static SqliteCommand Command(SqliteConnection conn, SqliteTransaction? tx, string sql, params (string name, object? value)[] args)
    {
        var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public const string Schema = """
        CREATE TABLE IF NOT EXISTS categories (
            category_id  INTEGER PRIMARY KEY AUTOINCREMENT,
            name         TEXT    NOT NULL UNIQUE,
            icon         TEXT    NOT NULL DEFAULT 'sparkles',
            sort_order   INTEGER NOT NULL,
            created_at   TEXT    NOT NULL,
            updated_at   TEXT    NOT NULL
        );

        CREATE TABLE IF NOT EXISTS topics (
            topic_id     INTEGER PRIMARY KEY AUTOINCREMENT,
            category_id  INTEGER NOT NULL REFERENCES categories(category_id),
            name         TEXT    NOT NULL UNIQUE,
            location     TEXT    NOT NULL,
            region       TEXT    NOT NULL,
            month        TEXT    NOT NULL,
            date_text    TEXT    NOT NULL,
            sort_order   INTEGER NOT NULL,
            overview          TEXT    NOT NULL DEFAULT '',
            research_status   TEXT    NOT NULL DEFAULT '',
            status_note       TEXT    NOT NULL DEFAULT '',
            source_note       TEXT    NOT NULL DEFAULT '',
            research_version  INTEGER NOT NULL DEFAULT 0,
            created_at   TEXT    NOT NULL,
            updated_at   TEXT    NOT NULL
        );
        CREATE INDEX IF NOT EXISTS ix_topics_category ON topics(category_id, sort_order);

        CREATE TABLE IF NOT EXISTS users (
            user_id        INTEGER PRIMARY KEY AUTOINCREMENT,
            username       TEXT NOT NULL UNIQUE COLLATE NOCASE,
            password_hash  TEXT NOT NULL,
            role           TEXT NOT NULL CHECK (role IN ('ADMIN', 'USER')),
            created_at     TEXT NOT NULL,
            updated_at     TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS presentations (
            presentation_id           INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_id                  INTEGER NOT NULL REFERENCES topics(topic_id),
            version_type              TEXT    NOT NULL CHECK (version_type IN ('ORIGINAL', 'REVISED')),
            version_no                INTEGER NOT NULL CHECK (version_no >= 1),
            title                     TEXT    NOT NULL,
            saved_by                  INTEGER NOT NULL REFERENCES users(user_id),
            saved_at                  TEXT    NOT NULL,
            based_on_presentation_id  INTEGER NULL REFERENCES presentations(presentation_id),
            source_note               TEXT    NOT NULL DEFAULT '',
            seed_version              INTEGER NULL,
            created_at                TEXT    NOT NULL,
            updated_at                TEXT    NOT NULL
        );
        CREATE UNIQUE INDEX IF NOT EXISTS ux_presentations_original ON presentations(topic_id) WHERE version_type = 'ORIGINAL';
        CREATE UNIQUE INDEX IF NOT EXISTS ux_presentations_revised ON presentations(topic_id, saved_by, version_no) WHERE version_type = 'REVISED';
        CREATE INDEX IF NOT EXISTS ix_presentations_user ON presentations(saved_by, saved_at);

        CREATE TABLE IF NOT EXISTS slides (
            slide_id         INTEGER PRIMARY KEY AUTOINCREMENT,
            presentation_id  INTEGER NOT NULL REFERENCES presentations(presentation_id) ON DELETE CASCADE,
            position         INTEGER NOT NULL CHECK (position >= 1),
            prev_slide_id    INTEGER NULL REFERENCES slides(slide_id) ON DELETE SET NULL,
            next_slide_id    INTEGER NULL REFERENCES slides(slide_id) ON DELETE SET NULL,
            title            TEXT    NOT NULL,
            body_text        TEXT    NOT NULL DEFAULT '',
            image_path       TEXT    NULL,
            image_credit     TEXT    NULL,
            layout           TEXT    NOT NULL DEFAULT 'bullets' CHECK (layout IN ('title', 'bullets', 'image')),
            created_at       TEXT    NOT NULL,
            updated_at       TEXT    NOT NULL,
            UNIQUE (presentation_id, position)
        );
        CREATE INDEX IF NOT EXISTS ix_slides_presentation ON slides(presentation_id, position);

        CREATE TABLE IF NOT EXISTS topic_sources (
            source_id    INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_id     INTEGER NOT NULL REFERENCES topics(topic_id) ON DELETE CASCADE,
            position     INTEGER NOT NULL CHECK (position >= 1),
            title        TEXT    NOT NULL,
            publisher    TEXT    NOT NULL,
            url          TEXT    NOT NULL,
            created_at   TEXT    NOT NULL,
            updated_at   TEXT    NOT NULL,
            UNIQUE (topic_id, position)
        );

        CREATE TABLE IF NOT EXISTS topic_photos (
            photo_id     INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_id     INTEGER NOT NULL REFERENCES topics(topic_id) ON DELETE CASCADE,
            position     INTEGER NOT NULL CHECK (position >= 1),
            file_path    TEXT    NOT NULL UNIQUE,
            author       TEXT    NOT NULL,
            license      TEXT    NOT NULL,
            license_url  TEXT    NOT NULL,
            file_page    TEXT    NOT NULL,
            caption      TEXT    NOT NULL,
            created_at   TEXT    NOT NULL,
            updated_at   TEXT    NOT NULL,
            UNIQUE (topic_id, position)
        );
        """;
}
