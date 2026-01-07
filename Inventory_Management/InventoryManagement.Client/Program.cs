using System.Text;
using System.Text.Json;

namespace InventoryManagement.Client;

/// <summary>
/// Console Client Application for Inventory Management System.
/// This client communicates with the Web API using HTTP and JSON.
/// </summary>
class Program
{
    private static readonly HttpClient _httpClient = new HttpClient();
    // Update this URL to match your API URL (check launchSettings.json in API project)
    // Default: https://localhost:7119/api/ or http://localhost:5266/api/
    private static readonly string ApiBaseUrl = "https://localhost:7119/api/";

    static async Task Main(string[] args)
    {
        Console.WriteLine("======================================");
        Console.WriteLine("  Inventory Management System");
        Console.WriteLine("======================================");
        Console.WriteLine();

        // Configure HttpClient
        _httpClient.BaseAddress = new Uri(ApiBaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
        
        // Note: For development with HTTPS, you may need to trust the self-signed certificate
        // Or use HTTP URL: http://localhost:5266/api/

        bool exit = false;

        while (!exit)
        {
            DisplayMenu();
            Console.Write("Enter your choice: ");
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await AddProduct();
                        break;
                    case "2":
                        await ViewAllProducts();
                        break;
                    case "3":
                        await ViewProductById();
                        break;
                    case "4":
                        await UpdateProduct();
                        break;
                    case "5":
                        await DeleteProduct();
                        break;
                    case "6":
                        await SearchProducts();
                        break;
                    case "7":
                        exit = true;
                        Console.WriteLine("Thank you for using Inventory Management System. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"\nError: Unable to connect to the API. Please ensure the API is running.");
                Console.WriteLine($"Details: {ex.Message}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}\n");
            }

            if (!exit)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        _httpClient.Dispose();
    }

    static void DisplayMenu()
    {
        Console.WriteLine("Menu Options:");
        Console.WriteLine("1. Add Product");
        Console.WriteLine("2. View All Products");
        Console.WriteLine("3. View Product by ID");
        Console.WriteLine("4. Update Product");
        Console.WriteLine("5. Delete Product");
        Console.WriteLine("6. Search Products");
        Console.WriteLine("7. Exit Application");
        Console.WriteLine();
    }

    static async Task AddProduct()
    {
        Console.WriteLine("\n=== Add New Product ===");
        
        var product = new Product();

        // Name validation
        Console.Write("Enter Product Name: ");
        product.Name = Console.ReadLine() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            Console.WriteLine("Error: Product name is required.");
            return;
        }

        // Category validation
        Console.Write("Enter Category: ");
        product.Category = Console.ReadLine() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(product.Category))
        {
            Console.WriteLine("Error: Category is required.");
            return;
        }

        // Price validation
        Console.Write("Enter Price: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price < 0)
        {
            Console.WriteLine("Error: Invalid price. Please enter a valid positive number.");
            return;
        }
        product.Price = price;

        // Quantity validation
        Console.Write("Enter Quantity: ");
        if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity < 0)
        {
            Console.WriteLine("Error: Invalid quantity. Please enter a valid positive number.");
            return;
        }
        product.Quantity = quantity;

        product.IsActive = true;

        try
        {
            var json = JsonSerializer.Serialize(product);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("products", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var createdProduct = JsonSerializer.Deserialize<Product>(responseContent, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                Console.WriteLine($"\nProduct added successfully!");
                Console.WriteLine($"Product ID: {createdProduct?.ProductId}");
            }
            else
            {
                Console.WriteLine($"\nError: {response.StatusCode} - {responseContent}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError adding product: {ex.Message}");
        }
    }

    static async Task ViewAllProducts()
    {
        Console.WriteLine("\n=== All Products ===");
        
        try
        {
            var response = await _httpClient.GetAsync("products");
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var products = JsonSerializer.Deserialize<List<Product>>(content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (products != null && products.Any())
                {
                    Console.WriteLine($"\nTotal Products: {products.Count}\n");
                    Console.WriteLine($"{"ID",-8} {"Name",-20} {"Category",-15} {"Price",-12} {"Quantity",-10} {"Active",-8} {"Created Date"}");
                    Console.WriteLine(new string('-', 100));

                    foreach (var product in products)
                    {
                        Console.WriteLine($"{product.ProductId,-8} {product.Name,-20} {product.Category,-15} " +
                                        $"${product.Price,-11:F2} {product.Quantity,-10} {(product.IsActive ? "Yes" : "No"),-8} " +
                                        $"{product.CreatedDate:yyyy-MM-dd}");
                    }
                }
                else
                {
                    Console.WriteLine("No products found.");
                }
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode} - {content}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving products: {ex.Message}");
        }
    }

    static async Task ViewProductById()
    {
        Console.WriteLine("\n=== View Product by ID ===");
        Console.Write("Enter Product ID: ");
        
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
        {
            Console.WriteLine("Error: Invalid product ID. Please enter a valid positive number.");
            return;
        }

        try
        {
            var response = await _httpClient.GetAsync($"products/{id}");
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var product = JsonSerializer.Deserialize<Product>(content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (product != null)
                {
                    Console.WriteLine("\nProduct Details:");
                    Console.WriteLine($"ID: {product.ProductId}");
                    Console.WriteLine($"Name: {product.Name}");
                    Console.WriteLine($"Category: {product.Category}");
                    Console.WriteLine($"Price: ${product.Price:F2}");
                    Console.WriteLine($"Quantity: {product.Quantity}");
                    Console.WriteLine($"Active: {(product.IsActive ? "Yes" : "No")}");
                    Console.WriteLine($"Created Date: {product.CreatedDate:yyyy-MM-dd HH:mm:ss}");
                }
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Product with ID {id} not found.");
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode} - {content}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving product: {ex.Message}");
        }
    }

    static async Task UpdateProduct()
    {
        Console.WriteLine("\n=== Update Product ===");
        Console.Write("Enter Product ID to update: ");
        
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
        {
            Console.WriteLine("Error: Invalid product ID. Please enter a valid positive number.");
            return;
        }

        // First, get the existing product
        try
        {
            var getResponse = await _httpClient.GetAsync($"products/{id}");
            if (!getResponse.IsSuccessStatusCode)
            {
                Console.WriteLine($"Product with ID {id} not found.");
                return;
            }

            var existingContent = await getResponse.Content.ReadAsStringAsync();
            var existingProduct = JsonSerializer.Deserialize<Product>(existingContent,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (existingProduct == null)
            {
                Console.WriteLine("Error: Could not retrieve product details.");
                return;
            }

            Console.WriteLine("\nCurrent Product Details:");
            Console.WriteLine($"Name: {existingProduct.Name}");
            Console.WriteLine($"Category: {existingProduct.Category}");
            Console.WriteLine($"Price: ${existingProduct.Price:F2}");
            Console.WriteLine($"Quantity: {existingProduct.Quantity}");
            Console.WriteLine($"Active: {(existingProduct.IsActive ? "Yes" : "No")}");
            Console.WriteLine();

            // Get updated values
            Console.Write("Enter new Name (press Enter to keep current): ");
            var nameInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nameInput))
            {
                existingProduct.Name = nameInput;
            }

            Console.Write("Enter new Category (press Enter to keep current): ");
            var categoryInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(categoryInput))
            {
                existingProduct.Category = categoryInput;
            }

            Console.Write("Enter new Price (press Enter to keep current): ");
            var priceInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(priceInput) && decimal.TryParse(priceInput, out decimal price) && price >= 0)
            {
                existingProduct.Price = price;
            }
            else if (!string.IsNullOrWhiteSpace(priceInput))
            {
                Console.WriteLine("Error: Invalid price. Keeping current value.");
            }

            Console.Write("Enter new Quantity (press Enter to keep current): ");
            var quantityInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(quantityInput) && int.TryParse(quantityInput, out int quantity) && quantity >= 0)
            {
                existingProduct.Quantity = quantity;
            }
            else if (!string.IsNullOrWhiteSpace(quantityInput))
            {
                Console.WriteLine("Error: Invalid quantity. Keeping current value.");
            }

            // Update
            var json = JsonSerializer.Serialize(existingProduct);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync($"products/{id}", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("\nProduct updated successfully!");
            }
            else
            {
                Console.WriteLine($"\nError: {response.StatusCode} - {responseContent}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating product: {ex.Message}");
        }
    }

    static async Task DeleteProduct()
    {
        Console.WriteLine("\n=== Delete Product ===");
        Console.Write("Enter Product ID to delete: ");
        
        if (!int.TryParse(Console.ReadLine(), out int id) || id <= 0)
        {
            Console.WriteLine("Error: Invalid product ID. Please enter a valid positive number.");
            return;
        }

        Console.Write($"Are you sure you want to delete product {id}? (yes/no): ");
        var confirmation = Console.ReadLine()?.ToLower();

        if (confirmation != "yes")
        {
            Console.WriteLine("Deletion cancelled.");
            return;
        }

        try
        {
            var response = await _httpClient.DeleteAsync($"products/{id}");

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Product with ID {id} deleted successfully!");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                Console.WriteLine($"Product with ID {id} not found.");
            }
            else
            {
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error: {response.StatusCode} - {content}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting product: {ex.Message}");
        }
    }

    static async Task SearchProducts()
    {
        Console.WriteLine("\n=== Search Products ===");
        Console.Write("Enter search term (name or category): ");
        
        var searchTerm = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            Console.WriteLine("Error: Search term cannot be empty.");
            return;
        }

        try
        {
            var response = await _httpClient.GetAsync($"products/search?searchTerm={Uri.EscapeDataString(searchTerm)}");
            var content = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                var products = JsonSerializer.Deserialize<List<Product>>(content,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (products != null && products.Any())
                {
                    Console.WriteLine($"\nSearch Results ({products.Count} found):\n");
                    Console.WriteLine($"{"ID",-8} {"Name",-20} {"Category",-15} {"Price",-12} {"Quantity",-10} {"Active",-8}");
                    Console.WriteLine(new string('-', 85));

                    foreach (var product in products)
                    {
                        Console.WriteLine($"{product.ProductId,-8} {product.Name,-20} {product.Category,-15} " +
                                        $"${product.Price,-11:F2} {product.Quantity,-10} {(product.IsActive ? "Yes" : "No"),-8}");
                    }
                }
                else
                {
                    Console.WriteLine($"No products found matching '{searchTerm}'.");
                }
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode} - {content}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error searching products: {ex.Message}");
        }
    }
}

/// <summary>
/// Product model for JSON serialization/deserialization.
/// This matches the Product entity structure from the API.
/// </summary>
public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}
