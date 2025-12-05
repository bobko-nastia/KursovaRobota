using Lab3New.Data;
using Lab3New.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3New.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProductRepository> _logger;

    public ProductRepository(AppDbContext context, ILogger<ProductRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Product> CreateAsync(Product product)
    {
        _logger.LogInformation("Creating product: {Name}", product.Name);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        _logger.LogInformation("Getting all products");
        return await _context.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting product by id: {Id}", id);
        return await _context.Products.FindAsync(id);
    }

    public async Task<Product> UpdateAsync(Product product)
    {
        _logger.LogInformation("Updating product: {Id}", product.Id);
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task DeleteAsync(Product product)
    {
        _logger.LogInformation("Deleting product: {Id}", product.Id);
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
    }
}
