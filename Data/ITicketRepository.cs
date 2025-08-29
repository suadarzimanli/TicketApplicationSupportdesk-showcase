using TicketApplication.Models;

namespace TicketApplication.Data
{
    public class TicketFilter
    {
        public string? Search { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Category { get; set; }
        public string? AssignedTo { get; set; }

        // NEW: paging + sorting
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; } = "CreatedDate"; // Title, Status, Priority, Category, CreatedDate
        public bool SortDesc { get; set; } = true;
    }

    public class DashboardCounts
    {
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ResolvedTickets { get; set; }
        public int UrgentTickets { get; set; }
    }

    public interface ITicketRepository
    {
        Task<IReadOnlyList<Ticket>> ListAsync(int limit = 50, string orderBy = "CreatedDate DESC");
        Task<IReadOnlyList<Ticket>> SearchAsync(TicketFilter filter);
        Task<int> CountAsync(TicketFilter filter);             // NEW
        Task<Guid> CreateAsync(Ticket ticket);

        Task<DashboardCounts> GetDashboardCountsAsync();
        Task<IReadOnlyList<Ticket>> ListRecentAsync(int count);

        Task<Ticket?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<Comment>> ListCommentsAsync(Guid ticketId);
        Task<Guid> AddCommentAsync(Comment comment);
        Task UpdateStatusAsync(Guid ticketId, string status);
        Task UpdateAssigneeAsync(Guid ticketId, string? assignedTo);

        Task UpdateAsync(Ticket ticket);
        Task DeleteAsync(Guid id);
    }
}
