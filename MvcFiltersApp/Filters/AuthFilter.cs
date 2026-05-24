using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MvcFiltersApp.Filters
{
    public class AuthFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            bool isLoggedIn = false; // simulate login

            if (!isLoggedIn)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}