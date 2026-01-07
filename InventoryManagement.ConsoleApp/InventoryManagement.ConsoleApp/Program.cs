using InventoryManagement.ConsoleApp;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

class Program
{
    static HttpClient client = new HttpClient();

    // ONE place for JSON options (IMPORTANT FIX)
    static JsonSerializerOptions jsonOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    static void Main()
    {
        // Must match Swagger URL
        client.BaseAddress = new Uri("https://localhost:7119/");

        while (true)
        {
            ShowMenu();
            Console.Write("Enter choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    GetAllProducts();
                    break;
                case "2":
                    GetProductById();
                    break;
                case "3":
                    CreateProduct();
                    break;
                case "4":
                    UpdateProduct();
                    break;
                case "5":
                    DeleteProduct();
                    break;
                case "6":
                    SearchProducts();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }
        }
    }

    // ---------------- MENU ----------------
    static void ShowMenu()
    {
        Console.WriteLine("\n--- Inventory Management ---");
        Console.WriteLine("1. View All Products");
        Console.WriteLine("2. View Product By Id");
        Console.WriteLine("3. Add Product");
        Console.WriteLine("4. Update Product");
        Console.WriteLine("5. Delete Product");
        Console.WriteLine("6. Search Products");
        Console.WriteLine("0. Exit");
    }

    // ---------------- GET ALL PRODUCTS ----------------
    static void GetAllProducts()
    {
        var response = client.GetAsync("api/Products").Result;

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Failed to fetch products");
            return;
        }

        string json = response.Content.ReadAsStringAsync().Result;
        var products = JsonSerializer.Deserialize<List<Product>>(json, jsonOptions);

        foreach (var p in products)
        {
            PrintProduct(p);
        }
    }

    // ---------------- GET PRODUCT BY ID ----------------
    static void GetProductById()
    {
        Console.Write("Enter Product Id: ");
        int id = int.Parse(Console.ReadLine());

        var response = client.GetAsync($"api/Products/{id}").Result;

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Product not found");
            return;
        }

        string json = response.Content.ReadAsStringAsync().Result;
        var product = JsonSerializer.Deserialize<Product>(json, jsonOptions);

        PrintProduct(product);
    }

    // ---------------- CREATE PRODUCT ----------------
    static void CreateProduct()
    {
        Product product = ReadProductInput();

        string json = JsonSerializer.Serialize(product);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = client.PostAsync("api/Products", content).Result;

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Failed to create product");
            return;
        }

        Console.WriteLine("Product created successfully");
    }

    // ---------------- UPDATE PRODUCT ----------------
    static void UpdateProduct()
    {
        Console.Write("Enter Product Id to update: ");
        int id = int.Parse(Console.ReadLine());

        Product product = ReadProductInput();
        product.ProductId = id;

        string json = JsonSerializer.Serialize(product);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = client.PutAsync($"api/Products/{id}", content).Result;

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Update failed");
            return;
        }

        Console.WriteLine("Product updated successfully");
    }

    // ---------------- DELETE PRODUCT ----------------
    static void DeleteProduct()
    {
        Console.Write("Enter Product Id to delete: ");
        int id = int.Parse(Console.ReadLine());

        var response = client.DeleteAsync($"api/Products/{id}").Result;

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Delete failed");
            return;
        }

        Console.WriteLine("Product deleted successfully");
    }

    // ---------------- SEARCH PRODUCTS ----------------
    static void SearchProducts()
    {
        Console.Write("Enter search term: ");
        string term = Console.ReadLine();

        var response = client.GetAsync($"api/Products/search?searchTerm={term}").Result;

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine("Search failed");
            return;
        }

        string json = response.Content.ReadAsStringAsync().Result;
        var products = JsonSerializer.Deserialize<List<Product>>(json, jsonOptions);

        foreach (var p in products)
        {
            PrintProduct(p);
        }
    }

    // ---------------- HELPER METHODS ----------------
    static Product ReadProductInput()
    {
        Product p = new Product();

        Console.Write("Name: ");
        p.Name = Console.ReadLine();

        Console.Write("Category: ");
        p.Category = Console.ReadLine();

        Console.Write("Price: ");
        p.Price = decimal.Parse(Console.ReadLine());

        Console.Write("Quantity: ");
        p.Quantity = int.Parse(Console.ReadLine());

        p.IsActive = true;
        p.CreatedDate = DateTime.Now;

        return p;
    }

    static void PrintProduct(Product p)
    {
        Console.WriteLine(
            $"Id: {p.ProductId}, Name: {p.Name}, Category: {p.Category}, Price: {p.Price}, Qty: {p.Quantity}, Active: {p.IsActive}"
        );
    }
}
