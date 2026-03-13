namespace TicketResolverBase.Models;

public enum TicketStatus   { Open, InProgress, Complete }
public enum TicketPriority { Low, Medium, High, Critical }
public enum TicketCategory { Hardware, Software, Network, Access, Other }
public enum TicketLanguage { English, French }

public class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketCategory Category { get; set; }
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public TicketLanguage Language { get; set; }
    public string? TranslatedTitle { get; set; }
    public string? TranslatedDescription { get; set; }
    public string? ResolutionNotes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Owner
    public int UserId { get; set; }
    public User? User { get; set; }
}
