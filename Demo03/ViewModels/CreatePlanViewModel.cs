using System.ComponentModel.DataAnnotations;

namespace Demo03.ViewModels;

public class CreatePlanViewModel
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100,000 EGP")]
    public decimal Price { get; set; }

    [Required]
    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
    public int DurationDays { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
