using Microsoft.AspNetCore.Mvc;

namespace MvcFiltersApp.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login()
        {
            return Content("Login Page - Please login first");
        }
    }
}