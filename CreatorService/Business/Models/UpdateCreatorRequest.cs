namespace CreatorService.Business.Models;

public class UpdateCreatorRequest
{
    public string? Name { get; set; }

    public int? Age { get; set; }

    public string? Location { get; set; }

    public string? Interests { get; set; }

    public string? Notes { get; set; }

    public string? ImageUrl { get; set; }
}

