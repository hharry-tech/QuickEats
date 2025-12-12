using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using quickeats.Models;
using System.IO;
using System.Linq;

namespace quickeats.Controllers
{
    public class RestaurantDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public RestaurantDashboardController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env; // required for WebRootPath
            _webHostEnvironment = env;
        }

        // GET: /RestaurantDashboard/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(int restaurantId, string password)
        {
            var restaurant = _context.Restaurants.FirstOrDefault(r => r.Id == restaurantId);

            if (restaurant != null && password == "rtb902a03")
            {
                HttpContext.Session.SetInt32("RestaurantId", restaurant.Id);
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Invalid Restaurant ID or Password";
            return View();
        }

        // GET: Dashboard
        public IActionResult Index()
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            if (restaurantId == null)
                return RedirectToAction("Login");

            ViewBag.MenuItems = _context.Dishes
                .Where(d => d.RestaurantId == restaurantId)
                .ToList();

            ViewBag.Gallery = _context.Galleries
                .Where(g => g.RestaurantId == restaurantId)
                .ToList();

            return View();
        }


        // GET: Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("RestaurantId");
            return RedirectToAction("Login");
        }

        // GET: /RestaurantDashboard/AddMenuItem
        
        [HttpGet]
        public IActionResult AddMenuItem(int? id)
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            if (restaurantId == null) return RedirectToAction("Login");

            Dish dish = new Dish();

            if (id.HasValue)
            {
                dish = _context.Dishes.FirstOrDefault(d => d.Id == id.Value && d.RestaurantId == restaurantId.Value);
                if (dish == null) return NotFound();
            }

            var allDishes = _context.Dishes
                .Where(d => d.RestaurantId == restaurantId.Value)
                .ToList();

            var model = new DishViewModel
            {
                NewDish = dish,
                AllDishes = allDishes
            };

            return View(model);
        }
        // POST: Add/Edit Dish
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddMenuItem(DishViewModel model)
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            if (restaurantId == null) return RedirectToAction("Login");

            if (ModelState.IsValid)
            {
                var dish = model.NewDish;
                dish.RestaurantId = restaurantId.Value;

                // Handle image upload
                if (dish.Dish_Image != null && dish.Dish_Image.Length > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/dishimages");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + dish.Dish_Image.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using var fileStream = new FileStream(filePath, FileMode.Create);
                    dish.Dish_Image.CopyTo(fileStream);

                    dish.ImagePath = "/dishimages/" + uniqueFileName;
                }

                if (dish.Id > 0)
                {
                    // Update existing dish
                    var existingDish = _context.Dishes.FirstOrDefault(d => d.Id == dish.Id && d.RestaurantId == restaurantId.Value);
                    if (existingDish != null)
                    {
                        existingDish.Name = dish.Name;
                        existingDish.Category = dish.Category;
                        existingDish.Price = dish.Price;
                        existingDish.Description = dish.Description;
                        if (!string.IsNullOrEmpty(dish.ImagePath))
                            existingDish.ImagePath = dish.ImagePath;

                        _context.Dishes.Update(existingDish);
                    }
                }
                else
                {
                    // Add new dish
                    _context.Dishes.Add(dish);
                }

                _context.SaveChanges();
                TempData["Success"] = dish.Id > 0 ? "Dish updated successfully!" : "Dish added successfully!";
                return RedirectToAction("AddMenuItem");
            }

            // Reload all dishes if model validation fails
            model.AllDishes = _context.Dishes
                .Where(d => d.RestaurantId == restaurantId.Value)
                .ToList();

            return View(model);
        }

        // POST: Delete Dish
        [HttpPost]
        public IActionResult DeleteMenuItem(int id)
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            if (restaurantId == null) return RedirectToAction("Login");

            var dish = _context.Dishes.FirstOrDefault(d => d.Id == id && d.RestaurantId == restaurantId.Value);
            if (dish != null)
            {
                _context.Dishes.Remove(dish);
                _context.SaveChanges();
                TempData["Success"] = "Dish deleted successfully!";
            }

            return RedirectToAction("AddMenuItem");
        }

        /// GET: Gallery Management
        [HttpGet]
        public IActionResult Gallery()
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            if (restaurantId == null)
                return RedirectToAction("Login");

            var model = new GalleryViewModel
            {
                AllImages = _context.Galleries
                            .Where(g => g.RestaurantId == restaurantId)
                            .ToList()
            };

            return View(model);
        }

        // POST: Upload Gallery Image
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Gallery(GalleryViewModel model)
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            if (restaurantId == null)
                return RedirectToAction("Login");

            if (ModelState.IsValid && model.NewGallery.Image != null && !string.IsNullOrEmpty(model.NewGallery.Title))
            {
                // Ensure folder exists
                string uploadsFolder = Path.Combine(_env.WebRootPath, "images/gallery");
                Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.NewGallery.Image.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.NewGallery.Image.CopyTo(stream);
                }

                model.NewGallery.ImagePath = "/images/gallery/" + uniqueFileName;
                model.NewGallery.RestaurantId = restaurantId.Value;

                _context.Galleries.Add(model.NewGallery);
                _context.SaveChanges();

                TempData["Success"] = "Image uploaded successfully!";
            }
            else
            {
                TempData["Error"] = "Please provide a title and select an image.";
            }

            return RedirectToAction("Gallery");
        }
        // GET: /RestaurantDashboard/EditGallery/5
        [HttpGet]
        public IActionResult EditGallery(int id)
        {
            var gallery = _context.Galleries.FirstOrDefault(g => g.Id == id);
            if (gallery == null) return NotFound();

            ViewBag.Active = "ManageGallery";
            return View(gallery); // create a separate EditGallery.cshtml
        }

        // POST: /RestaurantDashboard/EditGallery
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditGallery(Gallery model)
        {
            if (ModelState.IsValid)
            {
                var gallery = _context.Galleries.FirstOrDefault(g => g.Id == model.Id);
                if (gallery == null) return NotFound();

                gallery.Title = model.Title;

                // Replace image if a new one is uploaded
                if (model.Image != null && model.Image.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images/gallery");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.Image.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.Image.CopyTo(fileStream);
                    }

                    gallery.ImagePath = "/images/gallery/" + uniqueFileName;
                }

                _context.SaveChanges();
                TempData["Success"] = "Gallery updated successfully!";
                return RedirectToAction("Gallery");
            }

            return View(model);
        }

        // GET: /RestaurantDashboard/DeleteGallery/5
        [HttpGet]
        public IActionResult DeleteGallery(int id)
        {
            var gallery = _context.Galleries.FirstOrDefault(g => g.Id == id);
            if (gallery == null) return NotFound();

            // Optionally delete the physical file
            if (!string.IsNullOrEmpty(gallery.ImagePath))
            {
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, gallery.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _context.Galleries.Remove(gallery);
            _context.SaveChanges();

            TempData["Success"] = "Gallery image deleted successfully!";
            return RedirectToAction("Gallery");
        }
        // GET: Orders list
        // GET: Orders page
        public IActionResult Orders()
        {
            int restaurantId = Convert.ToInt32(HttpContext.Session.GetInt32("RestaurantId"));
            var orders = _context.Orders
                .Where(o => o.RestaurantId == restaurantId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            return View(orders);
        }

        // GET: Edit order page
        [HttpGet]
        public IActionResult EditOrder(int id)
        {
            int restaurantId = Convert.ToInt32(HttpContext.Session.GetInt32("RestaurantId"));
            var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.RestaurantId == restaurantId);

            if (order == null)
            {
                TempData["Error"] = "Order not found!";
                return RedirectToAction("Orders");
            }

            return View(order);
        }

        // POST: Edit order submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditOrder(Order model)
        {
            if (!ModelState.IsValid)
                return View(model);

            int restaurantId = Convert.ToInt32(HttpContext.Session.GetInt32("RestaurantId"));
            var order = _context.Orders.FirstOrDefault(o => o.Id == model.Id && o.RestaurantId == restaurantId);

            if (order == null)
            {
                TempData["Error"] = "Order not found!";
                return RedirectToAction("Orders");
            }

            // Update fields
            order.Quantity = model.Quantity;
            order.CustomerName = model.CustomerName;
            order.Email = model.Email;
            order.Phone = model.Phone;
            order.Address = model.Address;
            order.PaymentMethod = model.PaymentMethod;

            // Recalculate total
            order.TotalPrice = order.DishPrice * order.Quantity;

            _context.SaveChanges();
            TempData["Success"] = "Order updated successfully!";
            return RedirectToAction("Orders");
        }

        // POST: Delete order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteOrder(int id)
        {
            int restaurantId = Convert.ToInt32(HttpContext.Session.GetInt32("RestaurantId"));
            var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.RestaurantId == restaurantId);

            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
                TempData["Success"] = "Order deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Order not found!";
            }

            return RedirectToAction("Orders");
        }
        // GET: Order Detail page
        [HttpGet]
        public IActionResult OrderDetail(int id)
        {
            int restaurantId = Convert.ToInt32(HttpContext.Session.GetInt32("RestaurantId"));
            var order = _context.Orders.FirstOrDefault(o => o.Id == id && o.RestaurantId == restaurantId);

            if (order == null)
            {
                TempData["Error"] = "Order not found!";
                return RedirectToAction("Orders");
            }

            return View(order);
        }


        // GET: /RestaurantDashboard/Reservations
        public IActionResult Reservations()
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            if (restaurantId == null)
                return RedirectToAction("Login");

            // Get the current restaurant
            var restaurant = _context.Restaurants.FirstOrDefault(r => r.Id == restaurantId);
            if (restaurant == null)
                return RedirectToAction("Login");

            // Get all reservations for this restaurant
            var reservations = _context.Reservations
                .Where(r => r.Restaurant == restaurant.Name)
                .OrderBy(r => r.Date)
                .ThenBy(r => r.Time)
                .ToList();

            ViewBag.Active = "Reservations"; // For nav highlighting
            return View(reservations);
        }

        public IActionResult Analytics()
        {
            int? restaurantId = HttpContext.Session.GetInt32("RestaurantId");
            if (restaurantId == null) return RedirectToAction("Login");

            var restaurant = _context.Restaurants.FirstOrDefault(r => r.Id == restaurantId);
            string restaurantName = restaurant?.Name ?? "";

            var restaurantOrders = _context.Orders
                .Where(o => o.RestaurantName == restaurantName)
                .ToList();

            var model = new AnalyticsViewModel
            {
                TotalRestaurants = 1, // single restaurant dashboard
                TotalDishes = _context.Dishes.Count(d => d.RestaurantId == restaurantId),
                TotalUsers = restaurantOrders.Select(o => o.Email).Distinct().Count(),
                TotalOrders = restaurantOrders.Count(),
                TotalRevenue = restaurantOrders.Sum(o => o.TotalPrice),
                LatestOrders = restaurantOrders.OrderByDescending(o => o.OrderDate).Take(5).ToList()
            };

            ViewBag.Active = "Analytics";
            return View(model);
        }


    }
}
