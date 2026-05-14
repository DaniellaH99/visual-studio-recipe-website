using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Recept.Models;

namespace Recept.Controllers
{
    public class RecipesController : Controller
    {
        public IActionResult Index()
        {
            using (ReceptModel db = new ReceptModel())
            {
                var recipe = db.Recipes.ToList();
                return View(recipe);
            }           
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(recipe nyrecept)
        {
            using (ReceptModel db = new ReceptModel())
            {
                var recipe = db.Recipes.Add(nyrecept);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }
    }
}
