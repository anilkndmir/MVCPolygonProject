using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCPolygonProject.Business;

namespace MVCPolygonProject.Controllers;

[Authorize]
public class MapController : Controller
{
    private readonly PolygonService _polygonService;

    public MapController(PolygonService polygonService)
    {
        _polygonService = polygonService;
    }

    public IActionResult Index() => View();

    public record SavePolygonRequest(string Name, string GeoJson);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePolygon([FromBody] SavePolygonRequest req)
    {
        if (req is null)
            return BadRequest(new { message = "Boş istek." });

        var name = (req.Name ?? "").Trim();
        var geoJson = (req.GeoJson ?? "").Trim();

        if (name.Length < 2)
            return BadRequest(new { message = "Polygon adı en az 2 karakter olmalı." });

        if (geoJson.Length < 10)
            return BadRequest(new { message = "Geometri boş görünüyor." });

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized(new { message = "Kullanıcı bulunamadı." });

        await _polygonService.AddPolygonAsync(name, geoJson, userId);

        return Ok(new { message = "Kaydedildi" });
    }
}
