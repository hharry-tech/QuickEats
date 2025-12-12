using Microsoft.EntityFrameworkCore;
using quickeats.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== Add Services =====
builder.Services.AddControllersWithViews();

// ✅ Register DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ HttpContext & Session
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// ===== Seed Default Data =====
using (var scope = app.Services.CreateScope())
{
    var _context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        // Seed default restaurant
        if (!_context.Restaurants.Any())
        {
            _context.Restaurants.Add(new Restaurant
            {
                Name = "Demo Restaurant",
                Location = "City",
                Category = "Category",
                Description = "Demo restaurant for testing"
            });
        }

        // Seed default rider
        if (!_context.RiderUsers.Any())
        {
            _context.RiderUsers.Add(new RiderUser
            {
                FullName = "Demo Rider",
                Email = "rider@quickeats.com",
                Password = "rider123",
                Phone = "0000000000",
                VehicleType = "Bike",
                VehicleNumber = "XX-00-0000",
                Status = "Active"
            });
        }

        _context.SaveChanges();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Seeding Error: " + ex.InnerException?.Message ?? ex.Message);
    }
}

// ===== Middleware =====
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// ===== Area Route =====
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Admin}/{action=Dashboard}/{id?}");

// ===== Default Route =====
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
