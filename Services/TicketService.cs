using Microsoft.EntityFrameworkCore;
using TicketResolverBase.Data;
using TicketResolverBase.Models;

namespace TicketResolverBase.Services;

public class TicketService
{
    private readonly AppDbContext    _db;
    private readonly TranslationService _tr;

    public TicketService(AppDbContext db, TranslationService tr)
    {
        _db = db;
        _tr = tr;
    }

    // ── Queries ───────────────────────────────────────────────────
    public async Task<List<Ticket>> GetAllAsync()
        => await _db.Tickets.Include(t => t.User)
                             .OrderByDescending(t => t.CreatedAt).ToListAsync();

    public async Task<List<Ticket>> GetByUserAsync(int userId)
        => await _db.Tickets.Where(t => t.UserId == userId)
                             .OrderByDescending(t => t.CreatedAt).ToListAsync();

    public async Task<Ticket?> GetByIdAsync(int id)
        => await _db.Tickets.Include(t => t.User).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<TicketStats> GetStatsAsync(int? userId = null)
    {
        var q = userId.HasValue
            ? _db.Tickets.Where(t => t.UserId == userId.Value)
            : _db.Tickets.AsQueryable();

        var list = await q.ToListAsync();
        return new TicketStats
        {
            Total      = list.Count,
            Open       = list.Count(t => t.Status == TicketStatus.Open),
            InProgress = list.Count(t => t.Status == TicketStatus.InProgress),
            Complete   = list.Count(t => t.Status == TicketStatus.Complete),
            English    = list.Count(t => t.Language == TicketLanguage.English),
            French     = list.Count(t => t.Language == TicketLanguage.French),
        };
    }

    // ── Mutations ─────────────────────────────────────────────────
    public async Task<Ticket> CreateAsync(Ticket ticket)
    {
        string detected      = _tr.DetectLanguage(ticket.Title + " " + ticket.Description);
        ticket.Language      = detected == "fr" ? TicketLanguage.French : TicketLanguage.English;
        string target        = ticket.Language == TicketLanguage.French ? "en" : "fr";
        ticket.TranslatedTitle       = await _tr.TranslateAsync(ticket.Title, target);
        ticket.TranslatedDescription = await _tr.TranslateAsync(ticket.Description, target);
        ticket.CreatedAt = ticket.UpdatedAt = DateTime.UtcNow;
        ticket.Status    = TicketStatus.Open;
        _db.Tickets.Add(ticket);
        Console.WriteLine(ticket);
        await _db.SaveChangesAsync();
        return ticket;
    }

    public async Task<Ticket> UpdateStatusAsync(int id, TicketStatus status, string? notes = null)
    {
        var ticket = await _db.Tickets.FindAsync(id)
            ?? throw new KeyNotFoundException($"Ticket {id} not found");
        ticket.Status    = status;
        ticket.UpdatedAt = DateTime.UtcNow;
        if (notes != null) ticket.ResolutionNotes = notes;
        await _db.SaveChangesAsync();
        return ticket;
    }

    public async Task DeleteAsync(int id)
    {
        var t = await _db.Tickets.FindAsync(id);
        if (t != null) { _db.Tickets.Remove(t); await _db.SaveChangesAsync(); }
    }
}

public class TicketStats
{
    public int Total { get; set; }
    public int Open { get; set; }
    public int InProgress { get; set; }
    public int Complete { get; set; }
    public int English { get; set; }
    public int French { get; set; }
}
