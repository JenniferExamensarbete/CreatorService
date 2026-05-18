namespace CreatorService.Business.Models;

public class Creator
{
    public string Id { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int Age { get; set; }
    public string? Location { get; set; }
    public string? Interests { get; set; }
    public string? Notes { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}