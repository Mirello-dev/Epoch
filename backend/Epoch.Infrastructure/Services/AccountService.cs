using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Data;
using Epoch.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Services;

public class AccountService(EpochDbContext db, IPasswordHasher passwordHasher)
{
    public async Task DeleteAsync(Guid userId, DeleteAccountRequest request, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw AppException.Unauthorized();

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new AppException(ErrorCodes.PasswordMismatch, "Password is incorrect.", 400);
        }

        // Stats tables are keyed by user id without FK cascade, so remove them
        // explicitly alongside the cascading auth/heartbeat rows.
        await db.DailyStats.Where(s => s.UserId == userId).ExecuteDeleteAsync(ct);
        await db.HourlyStats.Where(s => s.UserId == userId).ExecuteDeleteAsync(ct);
        await db.LeaderboardCache.Where(s => s.UserId == userId).ExecuteDeleteAsync(ct);

        db.Users.Remove(user);
        await db.SaveChangesAsync(ct);
    }
}
