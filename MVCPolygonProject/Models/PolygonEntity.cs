using System.ComponentModel.DataAnnotations.Schema;

namespace MVCPolygonProject.Models;

public class PolygonEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    
    [Column(TypeName = "nvarchar(max)")]
    public string GeoJson { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public AppUser User { get; set; } = null!;
}
