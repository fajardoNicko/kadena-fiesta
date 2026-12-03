using System.Text.RegularExpressions;
using KadenaFiesta.Data;
using KadenaFiesta.Domain;

namespace KadenaFiesta.Services;

public sealed partial class UserAccounts
{
    private readonly KadenaDb _db;
    public UserAccounts(KadenaDb db) => _db = db;

    [GeneratedRegex("^[A-Za-z0-9._-]{3,30}$")]
    private static partial Regex UsernamePattern();

    public AppUser? Find(string? username)
    {
        if (string.IsNullOrWhiteSpace(username)) return null;
        using var conn = _db.Open();
        using var cmd = KadenaDb.Command(conn, null, "SELECT user_id, username, role FROM users WHERE username = $u", ("$u", username.Trim()));
        using var r = cmd.ExecuteReader();
        return r.Read() ? new AppUser { Id = r.GetInt32(0), Username = r.GetString(1), Role = r.GetString(2) } : null;
    }

    public AppUser? Verify(string? username, string? password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return null;
        using var conn = _db.Open();
        using var cmd = KadenaDb.Command(conn, null, "SELECT user_id, username, role, password_hash FROM users WHERE username = $u", ("$u", username.Trim()));
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        try
        {
            if (!BCrypt.Net.BCrypt.Verify(password, r.GetString(3))) return null;
        }
        catch (BCrypt.Net.SaltParseException) { return null; }
        return new AppUser { Id = r.GetInt32(0), Username = r.GetString(1), Role = r.GetString(2) };
    }

    public AppUser Register(string? username, string? password, string? confirm)
    {
        var name = (username ?? "").Trim();
        if (!UsernamePattern().IsMatch(name))
            throw new KadenaException("Username must be 3–30 characters: letters, numbers, dot, dash or underscore.");
        if (string.IsNullOrEmpty(password) || password.Length < 8)
            throw new KadenaException("Password must be at least 8 characters.");
        if (password != confirm) throw new KadenaException("The two passwords do not match.");
        using var conn = _db.Open();
        using var tx = conn.BeginTransaction();
        if (KadenaDb.Scalar<long>(conn, tx, "SELECT COUNT(*) FROM users WHERE username = $u", ("$u", name)) > 0)
            throw new KadenaException($"The username \"{name}\" is already taken. Try another one.");
        long id = KadenaDb.InsertUser(conn, tx, name, password, Roles.User, KadenaDb.Now());
        tx.Commit();
        return new AppUser { Id = (int)id, Username = name, Role = Roles.User };
    }

    public int Count()
    {
        using var conn = _db.Open();
        return (int)KadenaDb.Scalar<long>(conn, null, "SELECT COUNT(*) FROM users");
    }
}
