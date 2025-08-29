using TicketApplication.Data;

namespace TicketApplication.Models
{
    public class TicketsIndexViewModel
    {
        public IReadOnlyList<Ticket> Items { get; set; } = Array.Empty<Ticket>();
        public int Total { get; set; }
        public TicketFilter Filter { get; set; } = new TicketFilter();

        public int PageCount => Filter.PageSize <= 0 ? 1 : (int)Math.Ceiling((double)Total / Filter.PageSize);
    }
}
