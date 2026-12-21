using System;

namespace Uppfinnaren.Models;

public interface IProductRepository
{
IEnumerable<Product> AllProducts { get; }
Product? GetProduct(int id);
IEnumerable<Product> GetProductsByCategory(int categoryId);
}
