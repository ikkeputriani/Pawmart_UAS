using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace PawMart.Api.Security;

public sealed record ApiSession(int UserId, string Role, DateTimeOffset ExpiresAt);

public sealed class ApiSessionStore
{
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(8);
    private readonly ConcurrentDictionary<string, ApiSession> sessions = new(StringComparer.Ordinal);

    public (string AccessToken, DateTimeOffset ExpiresAt) Create(int userId, string role)
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var (token, session) in sessions)
        {
            if (session.ExpiresAt <= now) sessions.TryRemove(token, out _);
        }

        var accessToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var expiresAt = now.Add(SessionLifetime);
        sessions[accessToken] = new ApiSession(userId, role, expiresAt);
        return (accessToken, expiresAt);
    }

    public bool TryGet(string accessToken, out ApiSession session)
    {
        session = null!;
        if (!sessions.TryGetValue(accessToken, out var current)) return false;
        if (current.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            sessions.TryRemove(accessToken, out _);
            return false;
        }

        session = current;
        return true;
    }
}
