using ExpensePlanner.Data;
using ExpensePlanner.Models;
using ExpensePlanner.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.UI.Services;
using IEmailSender = ExpensePlanner.Services.IEmailSender; // Alias to resolve ambiguity

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;          // allow immediate login after register
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;        // relax complexity to avoid "non alphanumeric" error
        options.Password.RequireDigit = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddSignInManager<SignInManager<ApplicationUser>>(); // Explicitly add SignInManager

// Add Razor Pages explicitly for Identity
builder.Services.AddRazorPages()
    .AddRazorPagesOptions(options =>
    {
        options.Conventions.AuthorizeAreaFolder("Identity", "/Account/Manage");
        options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Login");
        options.Conventions.AllowAnonymousToAreaPage("Identity", "/Account/Register");
    });

// Explicitly add SignInManager to resolve the issue
builder.Services.AddScoped<SignInManager<ApplicationUser>>();

// MVC + Razor
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// Services
builder.Services.AddScoped<IAutoCategorizer, SimpleAutoCategorizer>();
builder.Services.AddScoped<IReportService, ReportService>();
// Use the no-op SMTP sender by default to avoid runtime SMTP errors during development
builder.Services.AddTransient<IEmailSender, SmtpEmailSender>();

// Add category provider service used by views/controllers
builder.Services.AddSingleton<ExpensePlanner.Services.ICategoryService, ExpensePlanner.Services.CategoryService>();

var app = builder.Build();

// Apply migrations at startup (adjusted for SQLite)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    try
    {
        // For SQLite we use EnsureCreated() to create the DB if missing.
        // Avoid performing ALTER TABLE at startup here.
        db.Database.EnsureCreated();

        // Seed data if necessary
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        SeeData.Initialize(db, userManager, roleManager); // Ensure seed data is added
    }
    catch (Exception ex)
    {
        // Log but do not rethrow to allow the app to start; manual migration recommended if needed.
        Console.WriteLine($"[ERROR] An error occurred while migrating or seeding the database: {ex.Message}");
        Console.WriteLine(ex.StackTrace);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}"); // Set Dashboard as the default controller
app.MapRazorPages(); // Ensure Razor Pages are mapped

// Redirect common non-area paths to the Identity area pages to prevent 404s when users hit /Account/*
// Preserve query string (ReturnUrl etc.)
app.MapGet("/Account/Login", (HttpContext ctx) =>
{
    var qs = ctx.Request.QueryString.HasValue ? ctx.Request.QueryString.Value : string.Empty;
    return Results.Redirect($"/Identity/Account/Login{qs}");
});
app.MapGet("/Account/Register", (HttpContext ctx) =>
{
    var qs = ctx.Request.QueryString.HasValue ? ctx.Request.QueryString.Value : string.Empty;
    return Results.Redirect($"/Identity/Account/Register{qs}");
});
app.MapGet("/Account/Logout", (HttpContext ctx) =>
{
    var qs = ctx.Request.QueryString.HasValue ? ctx.Request.QueryString.Value : string.Empty;
    return Results.Redirect($"/Identity/Account/Logout{qs}");
});
app.MapGet("/Account/Manage", (HttpContext ctx) =>
{
    var qs = ctx.Request.QueryString.HasValue ? ctx.Request.QueryString.Value : string.Empty;
    return Results.Redirect($"/Identity/Account/Manage{qs}");
});

app.Run();
