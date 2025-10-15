using hotelmanagement.Models;
 // Your DbContext namespace
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ Add services to the container
builder.Services.AddControllersWithViews(); // or AddRazorPages()

// 2️⃣ Add DbContext (this is where you put your code)
builder.Services.AddDbContext<HotelContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("HotelDB"),
        new MySqlServerVersion(new Version(8, 0, 37))
    ));

// 3️⃣ Build the app
var app = builder.Build();

// 4️⃣ Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Main}/{action=Index}/{id?}");

app.Run();
