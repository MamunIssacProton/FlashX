using Microsoft.AspNetCore.Mvc;

namespace FlashX.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetProducts()
    {
        return Ok(new { message = "Get all products" });
    }

    [HttpGet("{id}")]
    public IActionResult GetProduct(Guid id)
    {
        return Ok(new { message = $"Get product with id: {id}" });
    }

    [HttpPost]
    public IActionResult CreateProduct([FromBody] object product)
    {
        return CreatedAtAction(nameof(GetProduct), new { id = Guid.NewGuid() }, product);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateProduct(Guid id, [FromBody] object product)
    {
        return Ok(new { message = $"Update product with id: {id}" });
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteProduct(Guid id)
    {
        return NoContent();
    }
}

