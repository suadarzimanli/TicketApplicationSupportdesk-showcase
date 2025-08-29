using Microsoft.AspNetCore.Mvc;
using TicketApplication.Data;

namespace TicketApplication.ViewComponents
{
    public class QuickStatsViewComponent : ViewComponent
    {
        private readonly ITicketRepository _repo;
        public QuickStatsViewComponent(ITicketRepository repo) => _repo = repo;

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var counts = await _repo.GetDashboardCountsAsync();
            return View(counts);
        }
    }
}
