using Microsoft.Data.SqlClient;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.Infrastructure.Repositories;

/// <summary>
/// Product repository implementation using ADO.NET.
/// Handles all database operations for products.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;
    private readonly ILogger<ProductRepository> _logger;

    public ProductRepository(
        IConfiguration configuration,
        ILogger<ProductRepository> logger)
    {
        _connectionString = configuration.GetConnectionString("ProductDB")
            ?? throw new InvalidOperationException(
                "Connection string 'ProductDB' not found.");

        _logger = logger;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string query = """
            SELECT ProductId, Name, Category, Price, Quantity, IsActive, CreatedDate
            FROM Products
            WHERE ProductId = @ProductId
            """;

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductId", id);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            return await reader.ReadAsync()
                ? MapToProduct(reader)
                : null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error retrieving product with ID {ProductId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        const string query = """
            SELECT ProductId, Name, Category, Price, Quantity, IsActive, CreatedDate
            FROM Products
            ORDER BY ProductId
            """;

        var products = new List<Product>();

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                products.Add(MapToProduct(reader));
            }

            return products;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all products");
            throw;
        }
    }

    public async Task<Product> CreateAsync(Product product)
    {
        const string query = """
            INSERT INTO Products (Name, Category, Price, Quantity, IsActive, CreatedDate)
            VALUES (@Name, @Category, @Price, @Quantity, @IsActive, @CreatedDate);
            SELECT CAST(SCOPE_IDENTITY() AS int);
            """;

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Category", product.Category);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@IsActive", product.IsActive);
            command.Parameters.AddWithValue("@CreatedDate", product.CreatedDate);

            await connection.OpenAsync();
            product.ProductId = (int)await command.ExecuteScalarAsync();

            _logger.LogInformation(
                "Product created. ProductId={ProductId}, Name={Name}",
                product.ProductId, product.Name);

            return product;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error creating product {ProductName}", product.Name);
            throw;
        }
    }

    public async Task<Product?> UpdateAsync(Product product)
    {
        const string query = """
            UPDATE Products
            SET Name=@Name, Category=@Category, Price=@Price,
                Quantity=@Quantity, IsActive=@IsActive
            WHERE ProductId=@ProductId
            """;

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductId", product.ProductId);
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Category", product.Category);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@IsActive", product.IsActive);

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
                return null;

            _logger.LogInformation(
                "Product updated. ProductId={ProductId}", product.ProductId);

            return product;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error updating product {ProductId}", product.ProductId);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string query =
            "DELETE FROM Products WHERE ProductId=@ProductId";

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductId", id);

            await connection.OpenAsync();
            var rows = await command.ExecuteNonQueryAsync();

            if (rows > 0)
            {
                _logger.LogInformation(
                    "Product deleted. ProductId={ProductId}", id);
                return true;
            }

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error deleting product {ProductId}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Product>> SearchAsync(string searchTerm)
    {
        const string query = """
            SELECT ProductId, Name, Category, Price, Quantity, IsActive, CreatedDate
            FROM Products
            WHERE Name LIKE @Term OR Category LIKE @Term
            ORDER BY ProductId
            """;

        var products = new List<Product>();

        try
        {
            using var connection = new SqlConnection(_connectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Term", $"%{searchTerm}%");

            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                products.Add(MapToProduct(reader));
            }

            _logger.LogInformation(
                "Search executed. Term={Term}, Count={Count}",
                searchTerm, products.Count);

            return products;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error searching products. Term={Term}", searchTerm);
            throw;
        }
    }

    private static Product MapToProduct(SqlDataReader reader)
    {
        return new Product
        {
            ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
            Name = reader.GetString(reader.GetOrdinal("Name")),
            Category = reader.GetString(reader.GetOrdinal("Category")),
            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
        };
    }
}
