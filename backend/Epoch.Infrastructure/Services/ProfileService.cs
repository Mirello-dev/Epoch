using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Services;

public class ProfileService(EpochDbContext db)
{
    public async Task<AuthUserResponse> UpdateAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw AppException.Unauthorized();

        if (request.ShowOnLeaderboard is not null)
        {
            user.ShowOnLeaderboard = request.ShowOnLeaderboard.Value;
        }

        if (request.PreferredLanguage is not null)
        {
            user.PreferredLanguage = request.PreferredLanguage;
        }

        if (request.PreferredTheme is not null)
        {
            user.PreferredTheme = request.PreferredTheme;
        }

        if (request.TimeZone is not null)
        {
            user.TimeZone = request.TimeZone;
        }

        await db.SaveChangesAsync(ct);

        return new AuthUserResponse(
            user.Id, user.Email, user.EmailVerified,
            user.ShowOnLeaderboard, user.PreferredLanguage, user.PreferredTheme, user.TimeZone);
    }
}
