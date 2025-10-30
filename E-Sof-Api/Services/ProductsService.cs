using E_Sof_Api.Data;
using E_Sof_Api.Models;
using Microsoft.EntityFrameworkCore;

namespace E_Sof_Api.Services;

public class ProductsService
{
    private readonly EShopDbContext _context;

    public ProductsService(EShopDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves all products, including their related categories.
    /// </summary>
    public async Task<List<Product>> GetAllProductsAsync()
    {
        var productsWithCategories = await _context.Products.Include(product => product.Categories).ToListAsync();

        return productsWithCategories;
    }

    /// <summary>
    /// Gets a product by its unique identifier, including categories.
    /// </summary>
    public async Task<Product?> GetProductByIdAsync(Guid productId)
    {
        var foundProduct = await _context.Products
            .Include(product => product.Categories)
            .FirstOrDefaultAsync(product => product.Id == productId);

        return foundProduct;
    }

    /// <summary>
    /// Adds a new product to the database and returns the created entity.
    /// </summary>
    public async Task<Product> AddProductAsync(Product newProduct)
    {
        _context.Products.Add(newProduct);
        await _context.SaveChangesAsync();
        return newProduct;
    }

    /// <summary>
    /// Updates an existing product. Returns true if successful, false if not found.
    /// </summary>
    public async Task<bool> UpdateProductAsync(Product updatedProduct)
    {
        var productInDb = await _context.Products
            .Include(product => product.Categories)
            .FirstOrDefaultAsync(product => product.Id == updatedProduct.Id);

        if(productInDb == null)
            return false;

        productInDb.Name = updatedProduct.Name;
        productInDb.Code = updatedProduct.Code;
        productInDb.Description = updatedProduct.Description;
        productInDb.Price = updatedProduct.Price;
        productInDb.Stock = updatedProduct.Stock;
        productInDb.ImageUrls = updatedProduct.ImageUrls;
        productInDb.Colors = updatedProduct.Colors;
        productInDb.Tags = updatedProduct.Tags;
        productInDb.Categories = updatedProduct.Categories;

        await _context.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// Deletes a product by its Id. Returns true if removed, false if not found.
    /// </summary>
    public async Task<bool> DeleteProductAsync(Guid productId)
    {
        var productToDelete = await _context.Products.FindAsync(productId);

        if(productToDelete == null)
            return false;

        _context.Products.Remove(productToDelete);
        await _context.SaveChangesAsync();
        return true;
    }
}
