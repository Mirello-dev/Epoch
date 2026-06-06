using Epoch.Core.Common;
using Epoch.Core.Dtos;
using Epoch.Core.Entities;
using Epoch.Infrastructure.Data;
using Epoch.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace Epoch.Infrastructure.Services;

public class ApiKeyService(EpochDbContext db, TimeProvider clock)
{
    public async Task<IReadOnlyList<ApiKeyResponse>> ListAsync(Guid userId, CancellationToken ct)
    {
        return await db.ApiKeys
            .Where(k => k.UserId == userId && k.RevokedAt == null)
            .OrderByDescending(k => k.CreatedAt)
            .Select(k => new ApiKeyResponse(k.Id, k.Name, k.CreatedAt, k.ExpiresAt, k.LastUsedAt))
            .ToListAsync(ct);
    }

    public async Task<CreatedApiKeyResponse> CreateAsync(Guid userId, CreateApiKeyRequest request, CancellationToken ct)
    {
        var generated = ApiKeyGenerator.Generate();
        var entity = new ApiKey
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = request.Name.Trim(),
            KeyHash = generated.Hash,
            ExpiresAt = request.ExpiresAt,
            CreatedAt = clock.GetUtcNow()
        };

        db.ApiKeys.Add(entity);
        await db.SaveChangesAsync(ct);

        return new CreatedApiKeyResponse(entity.Id, entity.Name, entity.CreatedAt, entity.ExpiresAt, generated.PlainText);
    }

    public async Task RevokeAsync(Guid userId, Guid keyId, CancellationToken ct)
    {
        var key = await db.ApiKeys
            .FirstOrDefaultAsync(k => k.Id == keyId && k.UserId == userId && k.RevokedAt == null, ct)
            ?? throw AppException.NotFound("API key not found.");

        key.RevokedAt = clock.GetUtcNow();
        await db.SaveChangesAsync(ct);
    }

    /// <summary>
    /// Resolves a plaintext API key to its owning record, enforcing revocation
    /// and expiry, and stamps last-used. Returns null when authentication fails.
    /// </summary>
    public async Task<ApiKey?> AuthenticateAsync(string plainKey, CancellationToken ct)
    {
        var hash = ApiKeyGenerator.HashOf(plainKey);
        var key = await db.ApiKeys.FirstOrDefaultAsync(k => k.KeyHash == hash, ct);

        if (key is null || key.RevokedAt is not null)
        {
            return null;
        }

        if (key.ExpiresAt is not null && key.ExpiresAt < clock.GetUtcNow())
        {
            return null;
        }

        key.LastUsedAt = clock.GetUtcNow();
        await db.SaveChangesAsync(ct);
        return key;
    }
}
