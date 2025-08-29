// File: Models/DashboardViewModel.cs
using TicketApplication.Data;

namespace TicketApplication.Models;

public class DashboardViewModel
{
    public DashboardCounts Counts { get; set; } = new();
    public IReadOnlyList<Ticket> RecentTickets { get; set; } = Array.Empty<Ticket>();
}
