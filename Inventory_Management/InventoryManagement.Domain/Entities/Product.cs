namespace InventoryManagement.Domain.Entities;

/// <summary>
/// Product entity representing a product in the inventory system.
/// This is the core domain entity with no dependencies on other projects.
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

    /// <summary>
    /// Validates that the product has valid business rules.
    /// This is a simple validation method that can be extended.
    /// </summary>
    public bool IsValid()
    {
        return !string.IsNullOrWhiteSpace(Name) &&
               !string.IsNullOrWhiteSpace(Category) &&
               Price >= 0 &&
               Quantity >= 0;
    }
}
