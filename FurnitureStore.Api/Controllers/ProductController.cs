using FurnitureStore.Api.Data;
using FurnitureStore.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStore.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    // GET /api/products?category=living-room&q=диван&minPrice=1000&maxPrice=20000&sort=price_asc
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll(
        string? category, string? q, decimal? minPrice, decimal? maxPrice, string? sort)
    {
        IEnumerable<Product> query = SeedData.Products;

        if (!string.IsNullOrWhiteSpace(category))
        {
            var cat = SeedData.Categories.FirstOrDefault(c => c.Slug == category);
            if (cat is null) return NotFound($"Категорію '{category}' не знайдено");
            query = query.Where(p => p.CategoryId == cat.Id);
        }

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => p.Title.Contains(q, StringComparison.OrdinalIgnoreCase));

        if (minPrice is not null) query = query.Where(p => p.Price >= minPrice);
        if (maxPrice is not null) query = query.Where(p => p.Price <= maxPrice);

        query = sort switch
        {
            "price_asc"  => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "popular"    => query.OrderByDescending(p => p.Rating),
            _            => query.OrderBy(p => p.Id),
        };

        return Ok(query.ToList());
    }

    // GET /api/products/5
    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = SeedData.Products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : Ok(product);
    }
}
