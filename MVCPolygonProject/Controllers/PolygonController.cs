using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCPolygonProject.Business;

namespace MVCPolygonProject.Controllers;

[Authorize]
public class PolygonController : Controller
{
    private readonly PolygonService _polygonService;

    public PolygonController(PolygonService polygonService)
    {
        _polygonService = polygonService;
    }

    private bool TryGetUserId(out int userId)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userIdStr, out userId);
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        if (!TryGetUserId(out var userId))
            return RedirectToAction("Login", "Account");

        var polygons = await _polygonService.GetUserPolygonsAsync(userId);
        return View(polygons);
    }

    [HttpGet]
    public async Task<IActionResult> Detail(int id)
    {
        if (!TryGetUserId(out var userId))
            return RedirectToAction("Login", "Account");

        // service imzası: (userId, id)
        var polygon = await _polygonService.GetUserPolygonByIdAsync(userId, id);

        if (polygon is null)
            return NotFound();

        return View(polygon);
    }
}
