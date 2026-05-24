using Microsoft.AspNetCore.Mvc;
using MvcFiltersApp.Filters;

namespace MvcFiltersApp.Controllers
{
    public class ProductController : Controller
    {
        [ServiceFilter(typeof(AuthFilter))]
        public IActionResult Index()
        {
            return Content("Product Page - Only logged in users can access");
        }

        public IActionResult Test()
        {
            throw new Exception("Testing error filter");
        }
    }
}