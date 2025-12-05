using Lab3New.DTOs;
using Lab3New.Models;
using Lab3New.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lab3New.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;

    public OrdersController(IOrderRepository orderRepository, IProductRepository productRepository)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
    }

    [HttpPost]
    public async Task<ActionResult<OrderReadDTO>> Create(OrderCreateDTO dto)
    {
        var products = new List<Product>();
        double totalPrice = 0;

        foreach (var productId in dto.Products)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
            {
                return BadRequest($"Product with ID {productId} not found.");
            }
            products.Add(product);
            totalPrice += product.Price;
        }

        var order = new Order
        {
            Products = products,
            TotalPrice = totalPrice
        };

        var createdOrder = await _orderRepository.CreateAsync(order);

        return CreatedAtAction(nameof(GetById), new { id = createdOrder.Id }, new OrderReadDTO
        {
            Id = createdOrder.Id,
            TotalPrice = createdOrder.TotalPrice,
            Products = createdOrder.Products.Select(p => p.Id).ToList()
        });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderReadDTO>>> GetAll()
    {
        var orders = await _orderRepository.GetAllAsync();
        var dtos = orders.Select(o => new OrderReadDTO
        {
            Id = o.Id,
            TotalPrice = o.TotalPrice,
            Products = o.Products.Select(p => p.Id).ToList()
        });

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderReadDTO>> GetById(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        return Ok(new OrderReadDTO
        {
            Id = order.Id,
            TotalPrice = order.TotalPrice,
            Products = order.Products.Select(p => p.Id).ToList()
        });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        await _orderRepository.DeleteAsync(order);
        return NoContent();
    }
}
