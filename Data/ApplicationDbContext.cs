using Microsoft.EntityFrameworkCore;
using quickeats.Models;
using static Azure.Core.HttpHeader;


    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // ✅ Added DbSet for all your models so EF Core creates tables for them
        public DbSet<Review> Reviews { get; set; }
        public DbSet<AskQuestion> AskQuestions { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Gallery> Galleries { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<AdminUser> AdminUsers { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
    public DbSet<RestaurantUser> RestaurantUsers { get; set; }

    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<RestaurantGallery> RestaurantGalleries { get; set; }
    public DbSet<Gallery> Gallery { get; set; }
    public DbSet<Coupon> Coupons { get; set; }
    public DbSet<RiderUser> RiderUsers { get; set; }

    public DbSet<SiteSetting> SiteSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ Tell EF to ignore non-mapped properties (Image file uploads)
            modelBuilder.Entity<Blog>().Ignore(b => b.Image);
            modelBuilder.Entity<Gallery>().Ignore(g => g.Image);
            modelBuilder.Entity<Dish>().Ignore(d => d.Dish_Image);

            // ✅ Seed default admin user credentials into the database
            modelBuilder.Entity<AdminUser>().HasData(new AdminUser
            {
                Id = 1,
                Email = "deepharsh2019@gmail.com",
                PasswordHash = "rtb902a03" // ⚠️ In production, store a hashed password instead
            });
        }
    }

