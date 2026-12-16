using System;

namespace Uppfinnaren.Models;

public class Product
{
public int Id { get; set; }
public string Name { get; set; } = string.Empty;
public string Description { get; set; } = string.Empty;
public string? ImageUrl { get; set; }
public Product (int id, string name, string description, string? imageUrl = null)
{
    Id = id;
    Name = name;
    Description = description;
    ImageUrl = imageUrl;

}
}
