using System.ComponentModel.DataAnnotations;

namespace Lab3New.Models;

public class Order
{
    public int Id { get; set; }

    public double TotalPrice { get; set; }

    public List<Product> Products { get; set; } = new();
}
