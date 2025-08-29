// File: Models/TicketDetailsViewModel.cs
namespace TicketApplication.Models
{
    public class TicketDetailsViewModel
    {
        public Ticket Ticket { get; set; } = new();
        public IReadOnlyList<Comment> Comments { get; set; } = Array.Empty<Comment>();
    }
}
