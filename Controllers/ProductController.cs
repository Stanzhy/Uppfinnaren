using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Uppfinnaren.Models;

namespace Uppfinnaren.Controllers;

public class ProductController : Controller
{
   private readonly IProductRepository _repository;
   private readonly ICategoryRepository _categoryRepository;

   public ProductController(IProductRepository repository, ICategoryRepository categoryRepository)
   {
      _repository = repository;
      _categoryRepository = categoryRepository;
   }

   public IActionResult Index(int Id)
   {
      ViewBag.Category = _categoryRepository.GetCategoryById(Id);
      return View(_repository.GetProductsByCategory(Id));
   }

   public IActionResult Error()
   {
      return View("Error", new ErrorViewModel
      {
         RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
      });
   }

}
