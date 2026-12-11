using FurnitureStore.Api.Data;
using FurnitureStore.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStore.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{   
    // GET /api/categories
    [HttpGet]
    public ActionResult<IEnumerable<Category>> GetAll() => Ok(SeedData.Categories);

    // GET /api/categories/living-room
    [HttpGet("{slug}")]
    public ActionResult<Category> GetBySlug(string slug)
    {
        var category = SeedData.Categories.FirstOrDefault(c => c.Slug == slug);
        return category is null ? NotFound() : Ok(category);
    }
}
