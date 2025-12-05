using Lab3New.Data;
using Lab3New.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3New.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;
    private readonly ILogger<OrderRepository> _logger;

    public OrderRepository(AppDbContext context, ILogger<OrderRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Order> CreateAsync(Order order)
    {
        _logger.LogInformation("Creating order with {Count} products", order.Products.Count);
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        _logger.LogInformation("Getting all orders");
        return await _context.Orders.Include(o => o.Products).ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Getting order by id: {Id}", id);
        return await _context.Orders.Include(o => o.Products).FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task DeleteAsync(Order order)
    {
        _logger.LogInformation("Deleting order: {Id}", order.Id);
        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
    }
}
