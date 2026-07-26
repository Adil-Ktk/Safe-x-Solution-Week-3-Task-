using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using BidProposalSystem.Data;
using BidProposalSystem.Models;

var builder = WebApplication.CreateBuilder(args);   //this creates a "builder" object that we can use to configure our web application, including services, middleware, and other settings.

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register our AppDbContext, telling it to use SQL Server
// with the connection string we defined in appsettings.json.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ------------------------------------------------
// Cookie Authentication setup.
// This tells ASP.NET Core: "when someone logs in, issue
// them a signed cookie; on every request, check that
// cookie to know who's logged in and what role they have."
// ------------------------------------------------
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // If a non-logged-in user tries to access a page that
        // requires login, send them here instead of a raw error.
        options.LoginPath = "/Account/CandidateLogin";

        // If a logged-in user tries to access a page their role
        // isn't allowed to see (e.g. a Candidate hitting a
        // Company-only page), send them here.
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// PasswordHasher is what turns a plain-text password like "1133"
// into a secure, one-way hashed string for storage — and later
// verifies a login attempt against that hash without ever storing
// or comparing plain text passwords directly.
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

var app = builder.Build();

// Configure the HTTP request pipeline. 
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// IMPORTANT: UseAuthentication must come before UseAuthorization,
// and both must come before MapControllerRoute — this is the
// order ASP.NET Core requires to correctly identify "who is this
// user" before checking "are they allowed to do this."
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// ------------------------------------------------
// One-time seeding: on every app startup, check if the
// Company account already exists. If not, create it once.
// This runs inside a "scope" so we can safely resolve
// AppDbContext and the password hasher here, outside of
// a normal HTTP request.
// ------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

    bool companyExists = db.Users.Any(u => u.Role == "Company");

    if (!companyExists)
    {
        var companyUser = new User
        {
            Username = "adil",
            Role = "Company",
            DisplayName = "Adil (SafeX Company Account)"
        };

        // HashPassword needs a User object as context, plus the
        // plain-text password to hash — it returns the secure
        // hash we then store instead of the real password.
        companyUser.PasswordHash = hasher.HashPassword(companyUser, "1133");

        db.Users.Add(companyUser);
        db.SaveChanges();
    }
}

app.Run();