using System.ComponentModel.DataAnnotations;
using LRentACar.Core;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace LRentACar.Infrastructure;

public sealed class DatabaseInitializer(
    IDbContextFactory<RentalsDbContext> contextFactory,
    IConfiguration configuration,
    IPasswordHasher<AdminUser> passwordHasher)
{
    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await db.Database.MigrateAsync(ct);

        if (!await db.BusinessSettings.AnyAsync(ct))
            db.BusinessSettings.Add(new BusinessSettings { Name = "L Rent A Car" });

        if (!await db.Categories.AnyAsync(ct))
        {
            var defaults = new[] { ("SUV", "suv"), ("4x4", "4x4"), ("Sedán", "sedan"), ("Compacto", "compacto"), ("Microbús", "microbus"), ("Pickup", "pickup") };
            db.Categories.AddRange(defaults.Select((item, index) => new Category { Name = item.Item1, Slug = item.Item2, SortOrder = index }));
        }

        if (!await db.AdminUsers.AnyAsync(ct))
        {
            var email = configuration["BootstrapAdmin:Email"]?.Trim().ToLowerInvariant();
            var password = configuration["BootstrapAdmin:Password"];
            if (!string.IsNullOrWhiteSpace(email) || !string.IsNullOrEmpty(password))
            {
                if (string.IsNullOrWhiteSpace(email) || email.Length > 254 || !new EmailAddressAttribute().IsValid(email))
                    throw new InvalidOperationException("BootstrapAdmin:Email debe ser un correo válido para crear el administrador inicial.");
                if (string.IsNullOrEmpty(password) || password.Length < 12 || password.Length > 128)
                    throw new InvalidOperationException("BootstrapAdmin:Password debe contener entre 12 y 128 caracteres.");
                var admin = new AdminUser { Email = email };
                admin.PasswordHash = passwordHasher.HashPassword(admin, password);
                db.AdminUsers.Add(admin);
            }
        }

        await db.SaveChangesAsync(ct);
    }
}

public sealed class AdminAuthenticationService(
    IDbContextFactory<RentalsDbContext> contextFactory,
    IPasswordHasher<AdminUser> passwordHasher)
{
    // Do comparable hashing work for an unknown address, without keeping shared mutable user state.
    private static readonly AdminUser DummyUser = new() { Id = Guid.Empty };
    private static readonly string DummyHash = new PasswordHasher<AdminUser>().HashPassword(DummyUser, "timing-placeholder-36f5f88967");

    public async Task<AdminUser?> AuthenticateAsync(string? email, string? password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email) || email.Length > 254 || string.IsNullOrEmpty(password) || password.Length > 128)
            return null;

        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await db.AdminUsers.SingleOrDefaultAsync(a => a.Email == normalizedEmail, ct);
        if (user is null)
        {
            passwordHasher.VerifyHashedPassword(DummyUser, DummyHash, password);
            return null;
        }

        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
            return null;
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, password);
            await db.SaveChangesAsync(ct);
        }
        return user;
    }

    public async Task<bool> HasAdminAsync(CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        return await db.AdminUsers.AnyAsync(ct);
    }
}
