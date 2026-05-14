using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Recept.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Recept.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(UserLogin userInfo, string returnUrl=null)
        {
            //kontrollera användarnamn
            bool userOk = CheckUser(userInfo);
            if (userOk == true)
            {
                // Allt stämmer, logga in användaren
                var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
                identity.AddClaim(new Claim(ClaimTypes.Name, userInfo.UserName));

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, 
                new ClaimsPrincipal(identity));
                
                //skicka användaren vidare till returnUrl om den finns annars till startsidan
                if(returnUrl != null)
                {
                    return Redirect(returnUrl);
                }
                else
                {
                    return RedirectToAction("Index", "User");
                }
            }
            ViewBag.ErrorMessage = "Wrong Username or Password";
            return View();
        }
        private bool CheckUser(UserLogin userInfo)
        {
            //kontrollera mot databas
            if(userInfo.UserName == "Daniella" && userInfo.PassWord == "dh1010")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<IActionResult>SignOut()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
