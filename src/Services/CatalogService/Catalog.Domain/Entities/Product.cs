
using Catalog.Domain.ValueObjects;

namespace Catalog.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string SKU { get; private set; } = string.Empty;

    public Money Price { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    // Required by EF Core
    private Product()
    {
    }

    // Create a new Product
    public Product(
        string name,
        string description,
        string sku,
        Money price)
    {
        ValidateName(name);
        ValidateDescription(description);
        ValidateSKU(sku);
        ValidatePrice(price);

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        SKU = sku.Trim();
        Price = price;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void ChangePrice(Money newPrice)
    {
        ValidatePrice(newPrice);

        Price = newPrice;
        SetUpdatedAt();
    }

    public void ChangeName(string newName)
    {
        ValidateName(newName);

        Name = newName.Trim();
        SetUpdatedAt();
    }

    public void UpdateDescription(string description)
    {
        ValidateDescription(description);

        Description = description?.Trim() ?? string.Empty;
        SetUpdatedAt();
    }

    public void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        SetUpdatedAt();
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (name.Trim().Length > 200)
            throw new ArgumentException(
                "Product name cannot exceed 200 characters.");
    }

    private static void ValidateDescription(string description)
    {
        if (description?.Length > 2000)
            throw new ArgumentException(
                "Description cannot exceed 2000 characters.");
    }

    private static void ValidateSKU(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("SKU is required.");

        if (sku.Trim().Length > 50)
            throw new ArgumentException(
                "SKU cannot exceed 50 characters.");
    }

    private static void ValidatePrice(Money price)
    {
        ArgumentNullException.ThrowIfNull(price);
    }

    private void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
