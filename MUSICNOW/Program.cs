using Microsoft.EntityFrameworkCore;

using MUSICNOW.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration["ConnectionStrings:MusicNowConnection"];
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Connection string 'MusicNowConnection' not found.");
}

builder.Services.AddDbContext<MusicDbContext>(opts => {
    opts.UseSqlServer(connectionString);
});
builder.Services.AddScoped<IMusicRepository, EFMusicRepository>();
builder.Services.AddScoped<IOrderRepository, EFOrderRepository>();
builder.Services.AddRazorPages();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
builder.Services.AddScoped<Cart>(sp => SessionCart.GetCart(sp));
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
var app = builder.Build();
app.UseStaticFiles();
app.UseSession();

app.MapControllerRoute("catpage", "{category}/Page{productPage:int}",
new { Controller = "Home", action = "Index" });



app.MapControllerRoute("page", "Page{productPage:int}",
new { Controller = "Home", action = "Index", productPage = 1 });


app.MapControllerRoute("category", "{category}",
new { Controller = "Home", action = "Index", productPage = 1 });


app.MapControllerRoute("pagination", "Products/Page{productPage}",
new { Controller = "Home", action = "Index", productPage = 1 });
app.MapDefaultControllerRoute();
app.MapRazorPages();

SeedData.EnsurePopulated(app);


app.Run();
