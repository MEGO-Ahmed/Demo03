using System.ComponentModel.DataAnnotations;

namespace Demo03.Models;

public class Plan
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(1, 3650)]
    public int DurationDays { get; set; }

    [Range(0, 1000000)]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;
}
