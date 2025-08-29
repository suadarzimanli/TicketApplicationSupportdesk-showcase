using System.ComponentModel.DataAnnotations;

namespace TicketApplication.Models;

public class Comment
{
    public Guid Id { get; set; }

    [Required]
    public Guid TicketId { get; set; }

    [Required, MaxLength(2000)]
    public string Content { get; set; } = string.Empty;

    public bool IsInternal { get; set; } = false;

    [MaxLength(128)]
    public string? AuthorName { get; set; }

    [EmailAddress, MaxLength(256)]
    public string? AuthorEmail { get; set; }

    public DateTime CreatedDate { get; set; }
}
