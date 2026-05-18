using System.ComponentModel.DataAnnotations;

namespace CreatorService.Business.Models;

public class CreateCreatorRequest
{
    [Required(ErrorMessage = "Namn krävs.")]
    [RegularExpression(
        @"^[A-Za-zÅÄÖåäö\s-]{2,80}$",
        ErrorMessage = "Namn får bara innehålla bokstäver och måste vara 2–80 tecken."
    )]
    public string Name { get; set; } = null!;

    [Range(0, 120, ErrorMessage = "Ålder måste vara mellan 0 och 120.")]
    public int Age { get; set; }

    [StringLength(100, ErrorMessage = "Bor-fältet får max vara 100 tecken.")]
    public string? Location { get; set; }

    [StringLength(500, ErrorMessage = "Intressen får max vara 500 tecken.")]
    public string? Interests { get; set; }

    [StringLength(2000, ErrorMessage = "Övrigt får max vara 2000 tecken.")]
    public string? Notes { get; set; }

    [Url(ErrorMessage = "Bild måste vara en giltig URL.")]
    public string? ImageUrl { get; set; }
}