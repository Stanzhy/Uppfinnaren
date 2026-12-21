using System;

namespace Uppfinnaren.Models;

public class CategoryRepository : ICategoryRepository
{
   private readonly UppfinnarenDbContext _context;
   public CategoryRepository(UppfinnarenDbContext context)
   {
      _context = context;
   }
   public IEnumerable<Category> AllCategories => _context.Categories.ToList();

   public Category? GetCategoryById(int id)
   {
      return _context.Categories.FirstOrDefault(c => c.CategoryId == id);
   }
}
