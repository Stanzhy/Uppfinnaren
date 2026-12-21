using System;


namespace Uppfinnaren.Models;

public class ProductRepository : IProductRepository
{

   private readonly UppfinnarenDbContext _context;
   public ProductRepository(UppfinnarenDbContext context)
   {
      _context = context;
   }

   public IEnumerable<Product> AllProducts
   {
      get { return _context.Products.ToList(); }
   }

   public Product? GetProduct(int id)
   {
      return _context.Products.FirstOrDefault(p => p.Id == id);
   }

   public IEnumerable<Product> GetProductsByCategory(int categoryId)
   {
      return _context.Products.Where(p => p.CategoryId == categoryId).ToList();
   }
}
