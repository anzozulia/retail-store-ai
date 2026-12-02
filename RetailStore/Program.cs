using Microsoft.EntityFrameworkCore;
using RetailStore.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<RetailStoreContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RetailStore")));

var app = builder.Build();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
