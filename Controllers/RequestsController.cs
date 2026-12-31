using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Relaydesk.Data;
using Relaydesk.Models;
namespace Relaydesk.Controllers;
[Authorize]
public class RequestsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, RequestStatus? status, RequestPriority? priority)
    {
        var q = db.ServiceRequests.Include(x => x.CreatedBy).AsQueryable();
        if (!User.IsInRole("Admin") && !User.IsInRole("Staff")) q = q.Where(x => x.CreatedById == User.FindFirstValue(ClaimTypes.NameIdentifier));
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(x => x.Title.Contains(search) || x.Description.Contains(search));
        if (status.HasValue) q = q.Where(x => x.Status == status);
        if (priority.HasValue) q = q.Where(x => x.Priority == priority);
        ViewBag.Search = search; ViewBag.Status = status; ViewBag.Priority = priority;
        return View(await q.OrderByDescending(x => x.CreatedAt).ToListAsync());
    }
    public IActionResult Create() => View(new ServiceRequest());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceRequest model)
    {
        ModelState.Remove(nameof(model.CreatedById)); ModelState.Remove(nameof(model.CreatedBy)); ModelState.Remove(nameof(model.AssignedTo));
        if (!ModelState.IsValid) return View(model);
        model.CreatedById = User.FindFirstValue(ClaimTypes.NameIdentifier)!; model.CreatedAt = DateTime.UtcNow;
        db.ServiceRequests.Add(model); await db.SaveChangesAsync();
        TempData["Success"] = "Your request has been submitted.";
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Details(int id)
    {
        var item = await db.ServiceRequests.Include(x => x.CreatedBy).Include(x => x.AssignedTo).Include(x => x.Comments).ThenInclude(x => x.Author).FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return NotFound();
        if (!CanView(item)) return Forbid();
        return View(item);
    }
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.ServiceRequests.FindAsync(id);
        if (item is null) return NotFound();
        if (!CanView(item)) return Forbid();
        return View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ServiceRequest input)
    {
        if (id != input.Id) return BadRequest();
        var item = await db.ServiceRequests.FindAsync(id);
        if (item is null) return NotFound();
        if (!CanView(item)) return Forbid();
        ModelState.Remove(nameof(input.CreatedById)); ModelState.Remove(nameof(input.CreatedBy)); ModelState.Remove(nameof(input.AssignedTo));
        if (!ModelState.IsValid) return View(input);
        item.Title = input.Title; item.Description = input.Description; item.Category = input.Category; item.Priority = input.Priority;
        if (User.IsInRole("Admin") || User.IsInRole("Staff")) item.Status = input.Status;
        item.UpdatedAt = DateTime.UtcNow; await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Comment(int id, string message)
    {
        var item = await db.ServiceRequests.FindAsync(id);
        if (item is null) return NotFound();
        if (!CanView(item)) return Forbid();
        if (string.IsNullOrWhiteSpace(message) || message.Length > 2000) { TempData["Error"] = "Please enter a valid comment."; return RedirectToAction(nameof(Details), new { id }); }
        db.RequestComments.Add(new RequestComment { ServiceRequestId = id, Message = message.Trim(), AuthorId = User.FindFirstValue(ClaimTypes.NameIdentifier)! });
        await db.SaveChangesAsync(); return RedirectToAction(nameof(Details), new { id });
    }
    private bool CanView(ServiceRequest item) => User.IsInRole("Admin") || User.IsInRole("Staff") || item.CreatedById == User.FindFirstValue(ClaimTypes.NameIdentifier);
}