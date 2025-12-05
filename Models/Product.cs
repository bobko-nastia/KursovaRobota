using System.ComponentModel.DataAnnotations;

namespace Lab3New.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue)]
    public double Price { get; set; }

    [Required]
    [RegularExpression("^(XS|S|M|L|XL)$")]
    public string Size { get; set; } = string.Empty;

    [Required]
    public string Color { get; set; } = string.Empty;
}
