using E_Sof_Api.Models;
using E_Sof_Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace E_Sof_Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductsService _productsService;

    public ProductsController(ProductsService productsService)
    {
        _productsService = productsService;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAllProducts()
    {
        var products = await _productsService.GetAllProductsAsync();
        return Ok(products);
    }

    // GET: api/products/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProductById(Guid id)
    {
        var product = await _productsService.GetProductByIdAsync(id);
        if(product == null)
        {
            return NotFound($"No product with ID '{id}' was found.");
        }
        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> AddProduct(Product newProduct)
    {
        var createdProduct = await _productsService.AddProductAsync(newProduct);
        return CreatedAtAction(nameof(GetProductById), new { id = createdProduct.Id }, createdProduct);
    }

    // PUT: api/products/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateProduct(Guid id, Product product)
    {
        if(id != product.Id)
        {
            return BadRequest("Product ID in the URL does not match the Product object's ID.");
        }

        var updated = await _productsService.UpdateProductAsync(product);
        if(!updated)
        {
            return NotFound($"No product with ID '{id}' was found for updating.");
        }

        return NoContent();
    }

    // DELETE: api/products/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProduct(Guid id)
    {
        var deleted = await _productsService.DeleteProductAsync(id);
        if(!deleted)
        {
            return NotFound($"No product with ID '{id}' was found for deletion.");
        }

        return NoContent();
    }
}
