using System;
using System.Diagnostics;

using Microsoft.AspNetCore.Mvc;
using Uppfinnaren.Models;

namespace Uppfinnaren.Controllers;

public class CategoryController : Controller
{
   private readonly ICategoryRepository _CategoryRepository;
   public CategoryController(ICategoryRepository repository)
   {
      _CategoryRepository = repository;
   }
   public IActionResult Index()
   {
      return View(_CategoryRepository.AllCategories);
   }

   public IActionResult Error()
   {
      return View("Error", new ErrorViewModel
      {
         RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
      });
   }

}
