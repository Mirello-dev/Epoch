using System.Security.Cryptography;
using System.Text;

namespace Epoch.Core.Dashboard;

/// <summary>
/// Produces a stable, non-reversible public label (e.g. "User #4821") from a
/// user id so the leaderboard never exposes email or identity.
/// </summary>
public static class AnonymousRank
{
    public static string ForUser(Guid userId)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(userId.ToString("N")));
        var number = (BitConverter.ToUInt32(hash, 0) % 10000);
        return $"User #{number:D4}";
    }
}
