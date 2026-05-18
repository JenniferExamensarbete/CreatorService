using System.ComponentModel.DataAnnotations;

namespace CreatorService.Data.Entities;

public class CreatorEntity
{
    [Key]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    public string Name { get; set; } = null!;

    public int Age { get; set; }

    public string? Location { get; set; }

    public string? Interests { get; set; }

    public string? Notes { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}