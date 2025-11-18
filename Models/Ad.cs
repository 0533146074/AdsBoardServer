using System.ComponentModel.DataAnnotations;

public class Ad
{
    public int Id { get; set; }
    [Required, MaxLength(120)]
    public string Title { get; set; } = string.Empty;
    [Required, MaxLength(2000)]
    public string Description { get; set; } = string.Empty;
    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }
    [MaxLength(60)]
    public string? Category { get; set; }
    [MaxLength(80)]
    public string? AuthorName { get; set; }
    [MaxLength(20)]
    public string? Phone { get; set; }
    [MaxLength(200)]
    public string? LocationText { get; set; }
    [MaxLength(300)]
    public string? ImageUrl { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? Address { get; set; }
}
