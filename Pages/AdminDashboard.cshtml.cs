using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MantapBases.Pages
{
    [Authorize(Roles = "admin")]
    public class AdminDashboardModel : PageModel
    {
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostLogoutAsync()
        {
            // Clear the authentication cookie session
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Redirect to HomePage (resolves the 'No page named /Index' exception)
            return RedirectToPage("/HomePage");
        }
    }
}