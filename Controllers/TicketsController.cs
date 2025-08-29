using Microsoft.AspNetCore.Mvc;
using TicketApplication.Data;
using TicketApplication.Models;
using System.Text;

namespace TicketApplication.Controllers;

public class TicketsController : Controller
{
    private readonly ITicketRepository _repo;

    public TicketsController(ITicketRepository repo) => _repo = repo;

    // GET /Tickets
    public async Task<IActionResult> Index(
        string? search, string? status, string? priority, string? category, string? assigned_to,
        int page = 1, int pageSize = 10, string? sortBy = "CreatedDate", string? sortDir = "desc")
    {
        var filter = new TicketFilter
        {
            Search = search,
            Status = status,
            Priority = priority,
            Category = category,
            AssignedTo = assigned_to,
            Page = page < 1 ? 1 : page,
            PageSize = pageSize <= 0 ? 10 : pageSize,
            SortBy = sortBy,
            SortDesc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase)
        };

        var items = await _repo.SearchAsync(filter);
        var total = await _repo.CountAsync(filter);

        var vm = new TicketsIndexViewModel
        {
            Items = items,
            Total = total,
            Filter = filter
        };

        ViewData["Title"] = "All Tickets";
        return View(vm);
    }


    // GET /Tickets/Create
    public IActionResult Create() => View(new Ticket
    {
        Priority = "medium",
        Category = "general",
        Status = "open"
    });

    // POST /Tickets/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ticket model)
    {
        if (!ModelState.IsValid)
            return View(model);

        model.Status = "open"; // like your React form
        model.CreatedBy = User?.Identity?.Name ?? "agent@company.com";

        await _repo.CreateAsync(model);
        return RedirectToAction(nameof(Index));
    }
    // GET /Tickets/Details/{id}
    public async Task<IActionResult> Details(Guid id)
    {
        var ticket = await _repo.GetByIdAsync(id);
        if (ticket is null) return NotFound();

        var comments = await _repo.ListCommentsAsync(id);
        var vm = new TicketDetailsViewModel { Ticket = ticket, Comments = comments };
        return View(vm);
    }

    // POST /Tickets/AddComment
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddComment(Guid ticketId, string content, bool isInternal = false)
    {
        if (ticketId == Guid.Empty || string.IsNullOrWhiteSpace(content))
            return RedirectToAction(nameof(Details), new { id = ticketId });

        var comment = new Comment
        {
            TicketId = ticketId,
            Content = content.Trim(),
            IsInternal = isInternal,
            AuthorName = User?.Identity?.Name ?? "Support Agent",
            AuthorEmail = "agent@company.com"
        };
        _ = await _repo.AddCommentAsync(comment);
        return RedirectToAction(nameof(Details), new { id = ticketId });
    }

    // POST /Tickets/UpdateStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(Guid id, string status)
    {
        if (id != Guid.Empty && !string.IsNullOrWhiteSpace(status))
            await _repo.UpdateStatusAsync(id, status);
        return RedirectToAction(nameof(Details), new { id });
    }

    // POST /Tickets/UpdateAssignee
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAssignee(Guid id, string? assignedTo)
    {
        await _repo.UpdateAssigneeAsync(id, string.IsNullOrWhiteSpace(assignedTo) ? null : assignedTo);
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET /Tickets/Edit/{id}
    public async Task<IActionResult> Edit(Guid id)
    {
        var ticket = await _repo.GetByIdAsync(id);
        if (ticket is null) return NotFound();
        return View(ticket);
    }

    // POST /Tickets/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Ticket model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        await _repo.UpdateAsync(model);
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    // POST /Tickets/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        if (id == Guid.Empty) return RedirectToAction(nameof(Index));
        await _repo.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    // GET /Tickets/ExportCsv
    public async Task<IActionResult> ExportCsv(
        string? search, string? status, string? priority, string? category, string? assigned_to,
        string? sortBy = "CreatedDate", string? sortDir = "desc")
    {
        // Build the same filter but fetch ALL matching rows (capped)
        var filter = new TicketFilter
        {
            Search = search,
            Status = status,
            Priority = priority,
            Category = category,
            AssignedTo = assigned_to,
            SortBy = sortBy,
            SortDesc = string.Equals(sortDir, "desc", StringComparison.OrdinalIgnoreCase),

            Page = 1,
            PageSize = 1 // temporary; we’ll replace with total
        };

        var total = await _repo.CountAsync(filter);
        // Safety cap to avoid huge downloads in dev; adjust if you want
        var cap = 50000;
        filter.PageSize = Math.Min(total <= 0 ? 1 : total, cap);

        var items = await _repo.SearchAsync(filter);

        var sb = new StringBuilder();
        sb.AppendLine("Id,Title,Description,Status,Priority,Category,AssignedTo,CustomerEmail,DueDate,CreatedDate,UpdatedDate");

        foreach (var t in items)
        {
            sb.AppendLine(string.Join(",",
                Csv(t.Id),
                Csv(t.Title),
                Csv(t.Description),
                Csv(t.Status),
                Csv(t.Priority),
                Csv(t.Category),
                Csv(t.AssignedTo),
                Csv(t.CustomerEmail),
                Csv(t.DueDate?.ToString("yyyy-MM-dd")),
                Csv(t.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss")),
                Csv(t.UpdatedDate?.ToString("yyyy-MM-dd HH:mm:ss"))
            ));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        var fileName = $"tickets_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv";
        return File(bytes, "text/csv", fileName);
    }

    private static string Csv(object? value)
    {
        var s = value?.ToString() ?? "";
        s = s.Replace("\"", "\"\""); // escape quotes for CSV
        return $"\"{s}\""; // always quote
    }


}
