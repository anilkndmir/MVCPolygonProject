using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCPolygonProject.Data;

namespace MVCPolygonProject.Controllers;

[Authorize]
public class PolygonController : Controller
{
    private readonly AppDbContext _db;

    public PolygonController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> List()
    {
        // Login olan kullanıcının Id'si (cookie auth -> NameIdentifier claim)
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdStr, out var userId))
            return RedirectToAction("Login", "Account");

        var polygons = await _db.Polygons
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(polygons);
    }
    public async Task<IActionResult> Detail(int id)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return RedirectToAction("Login", "Account");

        var polygon = await _db.Polygons
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (polygon is null)
            return NotFound();

        return View(polygon);
    }

}
