using System.ComponentModel.DataAnnotations;

namespace CreatorService.Business.Models;

public class CreateCreatorRequest
{
    [Required]
    public string Name { get; set; } = null!;

    public int Age { get; set; }

    public string? Location { get; set; }

    public string? Interests { get; set; }

    public string? Notes { get; set; }

    public string? ImageUrl { get; set; }
}