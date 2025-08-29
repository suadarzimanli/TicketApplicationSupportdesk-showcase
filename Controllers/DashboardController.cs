// File: Controllers/DashboardController.cs
using Microsoft.AspNetCore.Mvc;
using TicketApplication.Data;
using TicketApplication.Models;

namespace TicketApplication.Controllers;

public class DashboardController : Controller
{
    private readonly ITicketRepository _repo;

    public DashboardController(ITicketRepository repo) => _repo = repo;

    public async Task<IActionResult> Index()
    {
        var vm = new DashboardViewModel
        {
            Counts = await _repo.GetDashboardCountsAsync(),
            RecentTickets = await _repo.ListRecentAsync(6)
        };
        return View(vm);
    }
}
