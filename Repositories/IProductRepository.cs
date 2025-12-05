using Lab3New.Models;

namespace Lab3New.Repositories;

public interface IProductRepository
{
    Task<Product> CreateAsync(Product product);
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product> UpdateAsync(Product product);
    Task DeleteAsync(Product product);
}
