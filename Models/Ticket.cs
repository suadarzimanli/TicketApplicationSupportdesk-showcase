using System.ComponentModel.DataAnnotations;

namespace TicketApplication.Models;

public class Ticket
{
    public Guid Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    // "open" | "in_progress" | "waiting_for_customer" | "resolved" | "closed"
    [Required, MaxLength(32)]
    public string Status { get; set; } = "open";

    // "low" | "medium" | "high" | "urgent"
    [Required, MaxLength(16)]
    public string Priority { get; set; } = "medium";

    // "technical" | "billing" | "feature_request" | "bug_report" | "general" | "account"
    [Required, MaxLength(32)]
    public string Category { get; set; } = "general";

    [EmailAddress, MaxLength(256)]
    public string? AssignedTo { get; set; }

    [Required, EmailAddress, MaxLength(256)]
    public string CustomerEmail { get; set; } = string.Empty;

    // semicolon-separated in DB; map to a string for now (we can make helpers later)
    public string? Tags { get; set; }

    public string? Resolution { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }

    [MaxLength(256)]
    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
