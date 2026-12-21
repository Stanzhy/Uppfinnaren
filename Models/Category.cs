using System;

namespace Uppfinnaren.Models;

public class Category
{
public int CategoryId { get; set; }
public string Name { get; set; } = string.Empty;
public string Beskrivning { get; set; } = string.Empty;
public string ImageUrl1 { get; set; } = string.Empty;
public string ImageUrl2 { get; set; } = string.Empty;

public Category(int categoryId, string name, string beskrivning, string imageUrl1 = "", string imageUrl2 = "")
{
    CategoryId = categoryId;
    Name = name;
    Beskrivning = beskrivning;
    ImageUrl1 = imageUrl1;
    ImageUrl2 = imageUrl2;
}
}
