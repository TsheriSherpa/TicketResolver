using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TicketResolverBase.Data;
using TicketResolverBase.Models;

namespace TicketResolverBase.Services;

public class UserService
{
    private readonly AppDbContext _db;

    public UserService(AppDbContext db) => _db = db;

    // ── Seed admin on first run ───────────────────────────────────
    public async Task SeedAdminAsync()
    {
        if (!await _db.Users.AnyAsync(u => u.Email == "admin@admin.com"))
        {
            _db.Users.Add(new User
            {
                FullName     = "Administrator",
                Email        = "admin@admin.com",
                PasswordHash = Hash("123456"),
                Role         = UserRole.Admin,
                CreatedAt    = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();
        }
    }

    public async Task<User?> ValidateAsync(string email, string password)
        => await _db.Users.FirstOrDefaultAsync(u =>
            u.Email == email.ToLower() && u.PasswordHash == Hash(password));

    public async Task<bool> EmailExistsAsync(string email)
        => await _db.Users.AnyAsync(u => u.Email == email.ToLower());

    public async Task<User> CreateAsync(string fullName, string email, string password)
    {
        var user = new User
        {
            FullName     = fullName,
            Email        = email.ToLower(),
            PasswordHash = Hash(password),
            Role         = UserRole.User,
            CreatedAt    = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User?> GetByEmailAsync(string email)
        => await _db.Users.FirstOrDefaultAsync(u => u.Email == email.ToLower());

    // ── Password hashing ─────────────────────────────────────────
    public static string Hash(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password + "TicketResolverSalt2025"));
        return Convert.ToBase64String(bytes);
    }
}
