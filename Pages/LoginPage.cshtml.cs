using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MantapBases.Pages
{
    public class LoginPageModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public LoginPageModel(ApplicationDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string Role { get; set; } = "pupil";

        [BindProperty]
        public bool Remember { get; set; }

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Validate inputs
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Sila isi nama pengguna/emel dan kata laluan.";
                return Page();
            }

            // 2. Find user by Username or Email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == Username || u.Email == Username);

            if (user == null)
            {
                ErrorMessage = "Nama pengguna atau kata laluan tidak sah.";
                return Page();
            }

            // 3. Verify password (handles both ASP.NET Identity hashes and plain text test passwords)
            bool passwordValid = false;
            try
            {
                var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, Password);
                if (result == PasswordVerificationResult.Success || result == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    passwordValid = true;
                }
            }
            catch (FormatException)
            {
                if (user.PasswordHash == Password)
                {
                    passwordValid = true;
                }
            }

            if (!passwordValid)
            {
                ErrorMessage = "Nama pengguna atau kata laluan tidak sah.";
                return Page();
            }

            // 4. Create authentication claims & sign in
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName ?? user.Username),
                new Claim(ClaimTypes.Role, user.Role ?? "pupil")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = Remember,
                ExpiresUtc = Remember ? DateTimeOffset.UtcNow.AddDays(14) : DateTimeOffset.UtcNow.AddHours(2)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // 5. Role-based redirect (At the very end of execution)
            if (string.Equals(user.Role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToPage("/AdminDashboard");
            }

            return RedirectToPage("/HomePage");
        }
    }
}