using Lab3New.Configuration;
using Lab3New.DTOs;
using Lab3New.Models;
using Lab3New.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Lab3New.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly AppConfig _config;
    private const string ProductsCacheKey = "products_all";

    public ProductsController(IProductRepository repository, IMemoryCache cache, IOptions<AppConfig> config)
    {
        _repository = repository;
        _cache = cache;
        _config = config.Value;
    }

    [HttpPost]
    public async Task<ActionResult<ProductReadDTO>> Create(ProductCreateDTO dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Size = dto.Size,
            Color = dto.Color
        };

        var createdProduct = await _repository.CreateAsync(product);
        _cache.Remove(ProductsCacheKey); // Invalidate cache

        return CreatedAtAction(nameof(GetById), new { id = createdProduct.Id }, new ProductReadDTO
        {
            Id = createdProduct.Id,
            Name = createdProduct.Name,
            Price = createdProduct.Price,
            Size = createdProduct.Size,
            Color = createdProduct.Color
        });
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductReadDTO>>> GetAll()
    {
        if (!_cache.TryGetValue(ProductsCacheKey, out IEnumerable<Product>? products))
        {
            products = await _repository.GetAllAsync();
            // Встановимо час життя кешу
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5))
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

            _cache.Set(ProductsCacheKey, products, cacheOptions);
        }

        if (products == null)
        {
            return Ok(Enumerable.Empty<ProductReadDTO>());
        }

        if (_config.MaxPageSize > 0)
        {
            products = products.Take(_config.MaxPageSize);
        }

        var dtos = products.Select(p => new ProductReadDTO
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Size = _config.EnableDetailedResponse ? p.Size : "Hidden",
            Color = _config.EnableDetailedResponse ? p.Color : "Hidden"
        });

        return Ok(dtos);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductReadDTO>> GetById(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        return Ok(new ProductReadDTO
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Size = _config.EnableDetailedResponse ? product.Size : "Hidden",
            Color = _config.EnableDetailedResponse ? product.Color : "Hidden"
        });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProductCreateDTO dto)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Size = dto.Size;
        product.Color = dto.Color;

        await _repository.UpdateAsync(product);
        _cache.Remove(ProductsCacheKey); // Invalidate cache

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        await _repository.DeleteAsync(product);
        _cache.Remove(ProductsCacheKey); // Invalidate cache

        return NoContent();
    }
}

