using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCPolygonProject.Data;
using MVCPolygonProject.Models;

namespace MVCPolygonProject.Controllers;

[Authorize]
public class MapController : Controller
{
    private readonly AppDbContext _db;

    public MapController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index() => View();

    // 🔹 DTO
    public record SavePolygonRequest(string Name, string GeoJson);

    // 🔹 POST: Polygon kaydet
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

        var entity = new PolygonEntity
        {
            Name = name,
            GeoJson = geoJson,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _db.Polygons.Add(entity);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Kaydedildi" });
    }
}
