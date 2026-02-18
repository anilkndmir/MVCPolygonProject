using Microsoft.EntityFrameworkCore;
using MVCPolygonProject.Data;
using MVCPolygonProject.Models;

namespace MVCPolygonProject.Business;

public class PolygonService
{
    private readonly AppDbContext _db;

    public PolygonService(AppDbContext db)
    {
        _db = db;
    }

    //Liste:login olan kullanıcıya ait polygonlar
    public Task<List<PolygonEntity>> GetUserPolygonsAsync(int userId)
    {
        return _db.Polygons
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    // sadece kendi polygonu ise döner
    public Task<PolygonEntity?> GetUserPolygonByIdAsync(int userId, int id)
    {
        return _db.Polygons
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId && p.Id == id);
    }

    // Kaydet
    public async Task<int> AddPolygonAsync(string name, string geoJson, int userId)
    {
        name = (name ?? "").Trim();
        geoJson = (geoJson ?? "").Trim();

        if (name.Length < 2) throw new ArgumentException("Polygon adı en az 2 karakter olmalı.", nameof(name));
        if (geoJson.Length < 10) throw new ArgumentException("Geometri boş görünüyor.", nameof(geoJson));

        var entity = new PolygonEntity
        {
            Name = name,
            GeoJson = geoJson,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _db.Polygons.Add(entity);
        await _db.SaveChangesAsync();

        return entity.Id;
    }

    // Güncelle (sağ tık düzenle -> yeni GeoJSON kaydet)
    public async Task<bool> UpdateGeoJsonAsync(int userId, int polygonId, string geoJson)
    {
        geoJson = (geoJson ?? "").Trim();
        if (geoJson.Length < 10) throw new ArgumentException("Geometri boş görünüyor.", nameof(geoJson));

        var polygon = await _db.Polygons
            .FirstOrDefaultAsync(p => p.UserId == userId && p.Id == polygonId);

        if (polygon is null) return false;

        polygon.GeoJson = geoJson;
        await _db.SaveChangesAsync();

        return true;
    }

    // Ad güncelle
    public async Task<bool> UpdateNameAsync(int userId, int polygonId, string name)
    {
        name = (name ?? "").Trim();
        if (name.Length < 2) throw new ArgumentException("Polygon adı en az 2 karakter olmalı.", nameof(name));

        var polygon = await _db.Polygons
            .FirstOrDefaultAsync(p => p.UserId == userId && p.Id == polygonId);

        if (polygon is null) return false;

        polygon.Name = name;
        await _db.SaveChangesAsync();

        return true;
    }

    // Sil
    public async Task<bool> DeleteAsync(int userId, int polygonId)
    {
        var polygon = await _db.Polygons
            .FirstOrDefaultAsync(p => p.UserId == userId && p.Id == polygonId);

        if (polygon is null) return false;

        _db.Polygons.Remove(polygon);
        await _db.SaveChangesAsync();

        return true;
    }
}
