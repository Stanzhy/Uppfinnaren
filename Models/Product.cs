using System;

namespace Uppfinnaren.Models;

public class Product
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public Product(int id, int categoryId, string name, string description, string? imageUrl = null)
    {
        Id = id;
        CategoryId = categoryId;
        Name = name;
        Description = description;
        ImageUrl = imageUrl;

    }
}
