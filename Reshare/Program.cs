
using Reshare.Data;
using Reshare.Data.Repositories;
using ReShare.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Get database connection string
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' not found."
    );

// Register ApplicationDbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Database developer exception page
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configure ASP.NET Core Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// Register existing repositories
builder.Services.AddScoped<IDonationRepository, DonationRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Register Generic Repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

// Register Sessions
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// Register MVC
builder.Services.AddControllersWithViews();

// Register SignalR
builder.Services.AddSignalR();
builder.Services.AddMemoryCache();

// Register Razor Pages for Identity
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

// Enable Sessions
app.UseSession();

// Authentication must come before Authorization
app.UseAuthentication();

app.UseAuthorization();

// SignalR Hub
app.MapHub<Reshare.Hubs.ChatHub>("/chatHub");

// MVC routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Identity Razor Pages
app.MapRazorPages();

app.Run();
