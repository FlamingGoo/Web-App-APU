using MantapBases;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Razor Pages
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/HomePage", "");
});

// 2. Register ApplicationDbContext with Entity Framework Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 3. Register PasswordHasher for dependency injection in LoginPageModel
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// 4. Configure Authentication & Cookies
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/LoginPage";
        options.AccessDeniedPath = "/LoginPage";
    });

var app = builder.Build();

// Run database seeding
SeedDatabase(app.Configuration.GetConnectionString("DefaultConnection")!);

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

// Database Seeding Logic
static void SeedDatabase(string connStr)
{
    // Create the database if it doesn't exist
    var csb = new SqlConnectionStringBuilder(connStr);
    string dbName = csb.InitialCatalog;
    csb.InitialCatalog = "master";
    using (var master = new SqlConnection(csb.ConnectionString))
    {
        master.Open();
        new SqlCommand($"IF DB_ID('{dbName}') IS NULL CREATE DATABASE [{dbName}]", master).ExecuteNonQuery();
    }

    using var conn = new SqlConnection(connStr);
    conn.Open();

    new SqlCommand(@"IF OBJECT_ID('Users','U') IS NULL
        CREATE TABLE Users (
          Id INT IDENTITY(1,1) PRIMARY KEY,
          Username NVARCHAR(50) UNIQUE NOT NULL,
          Email NVARCHAR(100) UNIQUE NOT NULL,
          FullName NVARCHAR(100) NOT NULL,
          PasswordHash NVARCHAR(255) NOT NULL,
          Role NVARCHAR(20) NOT NULL DEFAULT 'pupil')", conn).ExecuteNonQuery();

    int count = (int)new SqlCommand("SELECT COUNT(*) FROM Users", conn).ExecuteScalar()!;
    if (count > 0) return;

    var hasher = new PasswordHasher<string>();
    void Add(string user, string email, string name, string role)
    {
        var cmd = new SqlCommand(
            "INSERT INTO Users (Username, Email, FullName, PasswordHash, Role) VALUES (@u,@e,@n,@h,@r)", conn);
        cmd.Parameters.AddWithValue("@u", user);
        cmd.Parameters.AddWithValue("@e", email);
        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@h", hasher.HashPassword("", "demo1234"));
        cmd.Parameters.AddWithValue("@r", role);
        cmd.ExecuteNonQuery();
    }

    Add("danial_spm24", "danial@mantap.edu.my", "Danial", "pupil");
    Add("arif", "arif@aiswa.edu.my", "Cikgu Arif", "teacher");
    Add("admin", "admin@mantap.edu.my", "Administrator", "admin");
}