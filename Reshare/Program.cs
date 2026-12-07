
using Reshare.Data;
using Reshare.Data.Repositories;
using ReShare.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
// Application builder create karta hai.

// Get database connection string
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    // appsettings.json se connection string leta hai.
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found."
    );
// Agar connection string nahi mili to error throw hoga.


// Register ApplicationDbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
// Entity Framework ko SQL Server ke saath connect karta hai.


// Database developer exception page
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
// Development mein database errors ki details show karta hai.


// Configure ASP.NET Core Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    // Login ke liye email confirmation required nahi.
})
.AddEntityFrameworkStores<ApplicationDbContext>();
// Identity ka user data ApplicationDbContext mein store hota hai.


// Register existing repositories
builder.Services.AddScoped<IDonationRepository, DonationRepository>();
// Interface ke liye DonationRepository provide karega.

builder.Services.AddScoped<IUserRepository, UserRepository>();
// Interface ke liye UserRepository provide karega.

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
// Interface ke liye CategoryRepository provide karega.


// Register Generic Repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
// Generic interface ke liye Generic Repository register karta hai.


// Register Sessions
builder.Services.AddDistributedMemoryCache();
// Session data ke liye in-memory storage support.

builder.Services.AddSession();
// Session services register karta hai.


// Register MVC
builder.Services.AddControllersWithViews();
// MVC Controllers aur Views enable karta hai.


// Register SignalR
builder.Services.AddSignalR();
// Real-time communication ke liye SignalR register karta hai.

builder.Services.AddMemoryCache();
// Application mein Memory Cache enable karta hai.


// Register Razor Pages for Identity
builder.Services.AddRazorPages();
// Identity ke Register/Login Razor Pages support karta hai.


var app = builder.Build();
// Registered services se actual application build karta hai.


// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
    // Development environment mein migrations endpoint enable.
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // Production mein errors ko Error page par handle karta hai.

    app.UseHsts();
    // HTTPS security policy enable karta hai.
}


app.UseHttpsRedirection();
// HTTP requests ko HTTPS par redirect karta hai.

app.UseStaticFiles();
// CSS, JavaScript aur images serve karta hai.

app.UseRouting();
// Incoming request ke liye appropriate route identify karta hai.


// Enable Sessions
app.UseSession();
// Session middleware enable karta hai.


// Authentication must come before Authorization
app.UseAuthentication();
// Check karta hai user logged in/authenticated hai ya nahi.

app.UseAuthorization();
// Check karta hai user ko resource access karne ki permission hai ya nahi.


// SignalR Hub
app.MapHub<Reshare.Hubs.ChatHub>("/chatHub");
// SignalR Hub ko /chatHub URL ke saath map karta hai.


// MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);
// Default route: Home Controller, Index Action.
// id optional parameter hai.


// Identity Razor Pages
app.MapRazorPages();
// Razor Pages ke routes map karta hai.

app.Run();
// Application start karta hai.
