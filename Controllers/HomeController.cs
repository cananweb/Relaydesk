using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Relaydesk.Data;
using Relaydesk.Models;
namespace Relaydesk.Controllers;
public class HomeController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        ViewBag.Total = await db.ServiceRequests.CountAsync();
        ViewBag.Open = await db.ServiceRequests.CountAsync(x => x.Status == RequestStatus.Open);
        ViewBag.Active = await db.ServiceRequests.CountAsync(x => x.Status == RequestStatus.InProgress || x.Status == RequestStatus.Waiting);
        ViewBag.Resolved = await db.ServiceRequests.CountAsync(x => x.Status == RequestStatus.Resolved || x.Status == RequestStatus.Closed);
        ViewBag.Recent = await db.ServiceRequests.Include(x => x.CreatedBy).OrderByDescending(x => x.CreatedAt).Take(6).ToListAsync();
        return View();
    }
}