using TicketApplication.Models;
using Microsoft.Extensions.Configuration;

namespace TicketApplication.Data
{
    public class SqlTicketRepository : ITicketRepository
    {
        private readonly string _connStr;

        // Keep constructor (so DI still works), but do NOT read secrets.
        public SqlTicketRepository(IConfiguration _)
        {
            _connStr = "REDACTED_FOR_SHOWCASE";
        }

        // ----- Listing / search / counts -----
        public Task<IReadOnlyList<Ticket>> ListAsync(int limit = 50, string orderBy = "CreatedDate DESC")
            => throw new NotImplementedException("// redacted in public showcase");

        public Task<IReadOnlyList<Ticket>> SearchAsync(TicketFilter filter)
            => throw new NotImplementedException("// redacted in public showcase");

        public Task<int> CountAsync(TicketFilter filter)
            => throw new NotImplementedException("// redacted in public showcase");

        // ----- Create / Update / Delete -----
        public Task<Guid> CreateAsync(Ticket ticket)
            => throw new NotImplementedException("// redacted in public showcase");

        public Task UpdateAsync(Ticket ticket)
            => throw new NotImplementedException("// redacted in public showcase");

        public Task DeleteAsync(Guid id)
            => throw new NotImplementedException("// redacted in public showcase");

        // ----- Dashboard helpers -----
        public Task<DashboardCounts> GetDashboardCountsAsync()
            => throw new NotImplementedException("// redacted in public showcase");

        public Task<IReadOnlyList<Ticket>> ListRecentAsync(int count)
            => throw new NotImplementedException("// redacted in public showcase");

        // ----- Details + Comments -----
        public Task<Ticket?> GetByIdAsync(Guid id)
            => throw new NotImplementedException("// redacted in public showcase");

        public Task<IReadOnlyList<Comment>> ListCommentsAsync(Guid ticketId)
            => throw new NotImplementedException("// redacted in public showcase");

        public Task<Guid> AddCommentAsync(Comment comment)
            => throw new NotImplementedException("// redacted in public showcase");

        public Task UpdateStatusAsync(Guid ticketId, string status)
            => throw new NotImplementedException("// redacted in public showcase");

        public Task UpdateAssigneeAsync(Guid ticketId, string? assignedTo)
            => throw new NotImplementedException("// redacted in public showcase");
    }
}
