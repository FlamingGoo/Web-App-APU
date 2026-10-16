using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace MantapBases.Pages
{
    public class RegisterPageModel : PageModel
    {
        private readonly IConfiguration _config;

        public RegisterPageModel(IConfiguration config)
        {
            _config = config;
        }

        [BindProperty] public string FullName { get; set; } = "";
        [BindProperty] public string Username { get; set; } = "";
        [BindProperty] public string Email { get; set; } = "";
        [BindProperty] public string School { get; set; } = "";
        [BindProperty] public string Password { get; set; } = "";
        [BindProperty] public string ConfirmPassword { get; set; } = "";
        [BindProperty] public string Role { get; set; } = "pupil";
        [BindProperty] public bool AcceptTerms { get; set; }

        public string ErrorMessage { get; set; } = "";

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            FullName = (FullName ?? "").Trim();
            Username = (Username ?? "").Trim();
            Email = (Email ?? "").Trim();
            School = (School ?? "").Trim();
            Password = Password ?? "";
            ConfirmPassword = ConfirmPassword ?? "";

            // Only students and teachers can self-register. Admin accounts are never created here.
            if (Role != "teacher") Role = "pupil";

            // ---- Server-side validation ----
            if (FullName.Length < 2 || FullName.Length > 100)
                return Fail("Please enter your full name.");

            if (!Regex.IsMatch(Username, @"^[A-Za-z0-9_.]{3,30}$"))
                return Fail("Username must be 3-30 characters (letters, numbers, underscore or dot).");

            if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || Email.Length > 100)
                return Fail("Please enter a valid email address.");

            if (School.Length < 2 || School.Length > 150)
                return Fail("Please enter your school and class.");

            if (Password.Length < 8)
                return Fail("Password must be at least 8 characters.");

            if (Password != ConfirmPassword)
                return Fail("Passwords do not match.");

            if (!AcceptTerms)
                return Fail("You must accept the Terms of Service and Privacy Policy.");

            string connStr = _config.GetConnectionString("DefaultConnection")!;

            try
            {
                using var conn = new SqlConnection(connStr);
                await conn.OpenAsync();

                // ---- Check for duplicates ----
                var check = new SqlCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username = @u OR Email = @e", conn);
                check.Parameters.AddWithValue("@u", Username);
                check.Parameters.AddWithValue("@e", Email);
                int exists = (int)(await check.ExecuteScalarAsync())!;
                if (exists > 0)
                    return Fail("That username or email is already registered.");

                // ---- Insert the new user (password is hashed) ----
                var hasher = new PasswordHasher<string>();
                var insert = new SqlCommand(
                    @"INSERT INTO Users (Username, Email, FullName, School, PasswordHash, Role)
                      VALUES (@u, @e, @n, @s, @h, @r)", conn);
                insert.Parameters.AddWithValue("@u", Username);
                insert.Parameters.AddWithValue("@e", Email);
                insert.Parameters.AddWithValue("@n", FullName);
                insert.Parameters.AddWithValue("@s", School);
                insert.Parameters.AddWithValue("@h", hasher.HashPassword("", Password));
                insert.Parameters.AddWithValue("@r", Role);
                await insert.ExecuteNonQueryAsync();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return Fail("That username or email is already registered.");
            }

            return RedirectToPage("/LoginPage", new { registered = "true" });
        }

        private IActionResult Fail(string message)
        {
            ErrorMessage = message;
            return Page();
        }
    }
}