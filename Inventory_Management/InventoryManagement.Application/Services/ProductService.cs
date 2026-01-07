using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Services;

/// <summary>
/// Product service implementation containing business logic.
/// This service orchestrates repository operations and applies business rules.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Product ID must be greater than zero.", nameof(id));

        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (!product.IsValid())
            throw new ArgumentException("Product data is invalid.", nameof(product));

        // Set default values
        product.CreatedDate = DateTime.Now;
        product.IsActive = true;

        return await _repository.CreateAsync(product);
    }

    public async Task<Product?> UpdateProductAsync(Product product)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (product.ProductId <= 0)
            throw new ArgumentException("Product ID must be greater than zero.", nameof(product));

        if (!product.IsValid())
            throw new ArgumentException("Product data is invalid.", nameof(product));

        return await _repository.UpdateAsync(product);
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Product ID must be greater than zero.", nameof(id));

        return await _repository.DeleteAsync(id);
    }

    public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            throw new ArgumentException("Search term cannot be empty.", nameof(searchTerm));

        return await _repository.SearchAsync(searchTerm);
    }
}
