using Microsoft.EntityFrameworkCore;
using MVCPolygonProject.Data;
using MVCPolygonProject.Models;

namespace MVCPolygonProject.Business;

public class AuthService
{
    private readonly AppDbContext _db;

    public AuthService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<AppUser?> FindByEmailAsync(string email)
    {
        email = NormalizeEmail(email);
        if (string.IsNullOrWhiteSpace(email)) return null;

        return await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<(bool ok, string? error)> RegisterAsync(string email, string passwordHash)
    {
        email = NormalizeEmail(email);

        if (string.IsNullOrWhiteSpace(email))
            return (false, "Email boş olamaz.");

        var exists = await _db.Users.AnyAsync(u => u.Email == email);
        if (exists)
            return (false, "Bu email zaten kayıtlı.");

        var user = new AppUser
        {
            Email = email,
            PasswordHash = passwordHash
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return (true, null);
    }

    private static string NormalizeEmail(string email)
        => (email ?? "").Trim().ToLowerInvariant();
}
