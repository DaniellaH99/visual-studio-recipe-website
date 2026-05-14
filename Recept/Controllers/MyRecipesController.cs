using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Recept.Controllers
{
    [Authorize]
    public class MyRecipesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
