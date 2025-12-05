using System.ComponentModel.DataAnnotations;

namespace Lab3New.DTOs;

public class OrderCreateDTO
{
    [Required]
    [MinLength(1)]
    public List<int> Products { get; set; } = new();
}

public class OrderReadDTO
{
    public int Id { get; set; }
    public double TotalPrice { get; set; }
    public List<int> Products { get; set; } = new();
}
