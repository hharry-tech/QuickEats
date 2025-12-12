using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using quickeats.Models; // Your models namespace
using System.Linq;

namespace quickeats.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===== Dashboard =====
        public IActionResult Dashboard()
        {
            // Fetch dynamic counts
            ViewBag.TotalRestaurants = _context.Restaurants.Count();
            ViewBag.TotalDishes = _context.Dishes.Count();
            ViewBag.OrdersToday = _context.Orders
                .Where(o => o.OrderDate.Date == DateTime.Today)
                .Count();
            ViewBag.Reservations = _context.Reservations.Count();
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalCoupons = _context.Coupons.Count();

            ViewBag.Active = "Dashboard";
            return View();
        }

        // ===== Add Restaurant =====
        [HttpGet]
        public IActionResult AddRestaurant()
        {
            ViewBag.Active = "Restaurants";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddRestaurant(Restaurant restaurant)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (restaurant.Image != null && restaurant.Image.Length > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/restaurants");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + restaurant.Image.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        restaurant.Image.CopyTo(fileStream);
                    }

                    restaurant.ImagePath = "/images/restaurants/" + uniqueFileName;
                }

                _context.Restaurants.Add(restaurant);
                _context.SaveChanges();

                TempData["Success"] = "Restaurant added successfully!";
                return RedirectToAction("AddRestaurant");
            }

            ViewBag.Active = "Restaurants";
            return View(restaurant);
        }

        // ===== View Restaurants =====
        public IActionResult Restaurants()
        {
            ViewBag.Active = "ViewRestaurants";
            var restaurants = _context.Restaurants.ToList();
            return View(restaurants);
        }

        // ===== Edit Restaurant =====
        [HttpGet]
        public IActionResult EditRestaurant(int id)
        {
            var restaurant = _context.Restaurants.Find(id);
            if (restaurant == null) return NotFound();

            ViewBag.Active = "ViewRestaurants";
            return View(restaurant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditRestaurant(Restaurant restaurant)
        {
            if (ModelState.IsValid)
            {
                // Handle image update
                if (restaurant.Image != null && restaurant.Image.Length > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/restaurants");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + restaurant.Image.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        restaurant.Image.CopyTo(fileStream);
                    }

                    restaurant.ImagePath = "/images/restaurants/" + uniqueFileName;
                }

                _context.Restaurants.Update(restaurant);
                _context.SaveChanges();
                TempData["Success"] = "Restaurant updated successfully!";
                return RedirectToAction("Restaurants");
            }
            ViewBag.Active = "ViewRestaurants";
            return View(restaurant);
        }

        // ===== Delete Restaurant =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteRestaurant(int id)
        {
            var restaurant = _context.Restaurants.Find(id);
            if (restaurant == null) return NotFound();

            // Optionally delete the image file
            if (!string.IsNullOrEmpty(restaurant.ImagePath))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", restaurant.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.Restaurants.Remove(restaurant);
            _context.SaveChanges();

            TempData["Success"] = "Restaurant deleted successfully!";
            return RedirectToAction("Restaurants");
        }


        // ===== Add New Dish =====
        [HttpGet]
        public IActionResult AddNewDish()
        {
            ViewBag.Active = "Dishes";

            // Dropdown for restaurants
            ViewBag.RestaurantList = _context.Restaurants
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                })
                .ToList();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddNewDish(Dish dish, IFormFile Dish_Image)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload
                if (Dish_Image != null && Dish_Image.Length > 0)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/dishes");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath); // Create folder if it doesn't exist
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Dish_Image.FileName);
                    var filePath = Path.Combine(folderPath, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        Dish_Image.CopyTo(stream);
                    }

                    dish.ImagePath = uniqueFileName;
                }

                _context.Dishes.Add(dish);
                _context.SaveChanges();

                TempData["Success"] = "Dish added successfully!";
                return RedirectToAction("AddNewDish");
            }

            // Re-populate dropdown if validation fails
            ViewBag.RestaurantList = _context.Restaurants
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                })
                .ToList();

            ViewBag.Active = "Dishes";
            return View(dish);
        }

        // ===== View Dishes =====
        public IActionResult ViewDishes()
        {
            ViewBag.Active = "ViewDishes";

            var dishes = _context.Dishes
                .Include(d => d.Restaurant) // Include Restaurant for display
                .ToList();

            return View(dishes);
        }

        // ===== Edit Dish =====
        [HttpGet]
        public IActionResult EditDish(int id)
        {
            var dish = _context.Dishes.Find(id);
            if (dish == null) return NotFound();

            ViewBag.Active = "ViewDishes";
            ViewBag.RestaurantList = _context.Restaurants
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                })
                .ToList();

            return View(dish);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditDish(Dish dish, IFormFile Dish_Image)
        {
            if (ModelState.IsValid)
            {
                // Handle image update
                if (Dish_Image != null && Dish_Image.Length > 0)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/dishes");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath); // Create folder if missing
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Dish_Image.FileName);
                    var filePath = Path.Combine(folderPath, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        Dish_Image.CopyTo(stream);
                    }

                    dish.ImagePath = uniqueFileName;
                }

                _context.Dishes.Update(dish);
                _context.SaveChanges();

                TempData["Success"] = "Dish updated successfully!";
                return RedirectToAction("ViewDishes");
            }

            // Re-populate dropdown if validation fails
            ViewBag.RestaurantList = _context.Restaurants
                .Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                })
                .ToList();

            ViewBag.Active = "ViewDishes";
            return View(dish);
        }

        // ===== Delete Dish =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteDish(int id)
        {
            var dish = _context.Dishes.Find(id);
            if (dish == null) return NotFound();

            _context.Dishes.Remove(dish);
            _context.SaveChanges();

            TempData["Success"] = "Dish deleted successfully!";
            return RedirectToAction("ViewDishes");
        }

        // ===== Blogs =====
        [HttpGet]
        public IActionResult UploadBlog()
        {
            ViewBag.Active = "Blogs";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UploadBlog(Blog blog)
        {
            if (ModelState.IsValid)
            {
                // Handle Image Upload
                if (blog.Image != null && blog.Image.Length > 0)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/blogs");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(blog.Image.FileName);
                    var filePath = Path.Combine(folderPath, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        blog.Image.CopyTo(stream);
                    }

                    blog.ImagePath = uniqueFileName;
                }

                _context.Blogs.Add(blog);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Blog uploaded successfully!";
                return RedirectToAction("UploadBlog");
            }

            ViewBag.Active = "Blogs";
            return View(blog);
        }

        // ===== View Blogs =====
        public IActionResult ViewBlogs()
        {
            ViewBag.Active = "ViewBlogs";
            var blogs = _context.Blogs.OrderByDescending(b => b.CreatedAt).ToList();
            return View(blogs);
        }

        // ===== Edit Blog =====
        [HttpGet]
        public IActionResult EditBlog(int id)
        {
            var blog = _context.Blogs.Find(id);
            if (blog == null) return NotFound();

            ViewBag.Active = "ViewBlogs";
            return View(blog); // <-- points to EditBlog.cshtml
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditBlog(Blog blog, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image != null && Image.Length > 0)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/blogs");
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    var filePath = Path.Combine(folderPath, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        Image.CopyTo(stream);
                    }

                    blog.ImagePath = uniqueFileName;
                }

                _context.Blogs.Update(blog);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Blog updated successfully!";
                return RedirectToAction("ViewBlogs");
            }

            return View(blog);
        }

        // ===== Delete Blog =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteBlog(int id)
        {
            var blog = _context.Blogs.FirstOrDefault(b => b.BlogId == id);
            if (blog == null) return NotFound();

            _context.Blogs.Remove(blog);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Blog deleted successfully!";
            return RedirectToAction("ViewBlogs");
        }

        // ===== Gallery =====
        [HttpGet]
        public IActionResult UploadGallery()
        {
            ViewBag.Active = "Gallery";
            ViewBag.Restaurants = _context.Restaurants.ToList();
            return View();
        }

        // ===== Upload Gallery (POST) =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UploadGallery(Gallery gallery, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image != null && Image.Length > 0)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/gallery");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    var filePath = Path.Combine(folderPath, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        Image.CopyTo(stream);
                    }

                    gallery.ImagePath = uniqueFileName;
                }

                _context.Gallery.Add(gallery);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Gallery image uploaded successfully!";
                return RedirectToAction("UploadGallery");
            }

            ViewBag.Restaurants = _context.Restaurants.ToList();
            ViewBag.Active = "Gallery";
            return View(gallery);
        }

        // ===== View Gallery =====
        public IActionResult ViewGallery()
        {
            ViewBag.Active = "ViewGallery";
            var galleryItems = _context.Gallery.Include(g => g.Restaurant).ToList();
            return View(galleryItems);
        }

        // ===== Edit Gallery (GET) =====
        [HttpGet]
        public IActionResult EditGallery(int id)
        {
            var gallery = _context.Gallery.Find(id);
            if (gallery == null) return NotFound();

            ViewBag.Active = "ViewGallery";
            ViewBag.Restaurants = _context.Restaurants.ToList();
            return View(gallery);
        }

        // ===== Edit Gallery (POST) =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditGallery(Gallery gallery, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image != null && Image.Length > 0)
                {
                    var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/gallery");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    var filePath = Path.Combine(folderPath, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        Image.CopyTo(stream);
                    }

                    gallery.ImagePath = uniqueFileName;
                }

                _context.Gallery.Update(gallery);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Gallery updated successfully!";
                return RedirectToAction("ViewGallery");
            }

            ViewBag.Restaurants = _context.Restaurants.ToList();
            ViewBag.Active = "ViewGallery";
            return View(gallery);
        }

        // ===== Delete Gallery =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteGallery(int id)
        {
            var gallery = _context.Gallery.Find(id);
            if (gallery == null) return NotFound();

            _context.Gallery.Remove(gallery);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Gallery deleted successfully!";
            return RedirectToAction("ViewGallery");
        }

        // ===== Users =====
        // ===== Users List =====
        public IActionResult Users()
        {
            ViewBag.Active = "Users";
            var users = _context.Users.ToList();
            return View(users); // expects Views/Admin/Users.cshtml
        }

        // ===== Edit User (GET) =====
        [HttpGet]
        public IActionResult EditUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            ViewBag.Active = "Users";
            return View(user); // expects Views/Admin/EditUser.cshtml
        }

        // ===== Edit User (POST) =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(User user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = _context.Users.Find(user.Id);
                if (existingUser == null) return NotFound();

                existingUser.FullName = user.FullName;
                existingUser.Email = user.Email;
                existingUser.Password = user.Password; // ideally hash it

                _context.Users.Update(existingUser);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "User updated successfully!";
                return RedirectToAction("Users");
            }

            ViewBag.Active = "Users";
            return View(user);
        }

        // ===== Delete User =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            _context.Users.Remove(user);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "User deleted successfully!";
            return RedirectToAction("Users");
        }


        // ===== Reservations =====
        // View all reservations
        public IActionResult Reservations()
        {
            ViewBag.Active = "Reservations";
            var reservations = _context.Reservations.ToList();
            return View(reservations);
        }

        // Reservation details
        public IActionResult ReservationDetails(int id)
        {
            var reservation = _context.Reservations.FirstOrDefault(r => r.Id == id);
            if (reservation == null) return NotFound();
            return View(reservation);
        }

        // Edit Reservation (GET)
        [HttpGet]
        public IActionResult EditReservation(int id)
        {
            var reservation = _context.Reservations.Find(id);
            if (reservation == null) return NotFound();
            return View(reservation);
        }

        // Edit Reservation (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditReservation(Reservation reservation)
        {
            if (ModelState.IsValid)
            {
                _context.Reservations.Update(reservation);
                _context.SaveChanges();
                TempData["Success"] = "Reservation updated successfully!";
                return RedirectToAction("Reservations");
            }
            return View(reservation);
        }

        // Delete Reservation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteReservation(int id)
        {
            var reservation = _context.Reservations.Find(id);
            if (reservation == null) return NotFound();

            _context.Reservations.Remove(reservation);
            _context.SaveChanges();
            TempData["Success"] = "Reservation deleted successfully!";
            return RedirectToAction("Reservations");
        }


        // ===== Orders =====
        public IActionResult Orders()
        {
            ViewBag.Active = "Orders";

            var orders = _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

        // ================= Order Details =================
        public IActionResult OrderDetails(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
                return NotFound();

            ViewBag.Active = "Orders";
            return View(order);
        }


        // ===== Edit Order GET =====
        [HttpGet]
        public IActionResult EditOrder(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found!";
                return RedirectToAction("Orders");
            }

            ViewBag.Active = "Orders";
            return View(order);
        }


        // ===== Edit Order POST =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditOrder(int id, Order updatedOrder)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Active = "Orders";
                return View(updatedOrder);
            }

            // Fetch the existing order from DB
            var existingOrder = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (existingOrder == null)
            {
                TempData["ErrorMessage"] = "Order not found!";
                return RedirectToAction("Orders");
            }

            // Update fields manually
            existingOrder.CustomerName = updatedOrder.CustomerName;
            existingOrder.Email = updatedOrder.Email;
            existingOrder.Phone = updatedOrder.Phone;
            existingOrder.Address = updatedOrder.Address;
            existingOrder.RestaurantName = updatedOrder.RestaurantName;
            existingOrder.DishName = updatedOrder.DishName;
            existingOrder.Quantity = updatedOrder.Quantity;
            existingOrder.DishPrice = updatedOrder.DishPrice;
            existingOrder.TotalPrice = updatedOrder.DishPrice * updatedOrder.Quantity;
            existingOrder.PaymentMethod = updatedOrder.PaymentMethod;
            existingOrder.OrderDate = updatedOrder.OrderDate;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Order updated successfully!";
            return RedirectToAction("Orders");
        }


        // ===== Delete Order =====
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteOrder(int id)
        {
            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();

            _context.Orders.Remove(order);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Order deleted successfully!";
            return RedirectToAction("Orders");
        }

        // ===== Coupons =====
        public IActionResult Coupons()
        {
            ViewBag.Active = "Coupons";
            var coupons = _context.Coupons.ToList();
            return View(coupons);
        }

        // ===== Analytics =====
        public IActionResult Analytics()
        {
            ViewBag.Active = "Analytics";

            // 1️⃣ Total Restaurants
            var totalRestaurants = _context.Restaurants.Count();

            // 2️⃣ Total Dishes
            var totalDishes = _context.Dishes.Count();

            // 3️⃣ Total Users
            var totalUsers = _context.Users.Count();

            // 4️⃣ Total Orders
            var totalOrders = _context.Orders.Count();

            // 5️⃣ Total Revenue (sum of all orders)
            var totalRevenue = _context.Orders.Sum(o => o.TotalPrice);

            // 6️⃣ Latest Orders (top 5)
            var latestOrders = _context.Orders
                                .OrderByDescending(o => o.OrderDate)
                                .Take(5)
                                .ToList();

            // 7️⃣ Pass to View via ViewModel
            var analyticsViewModel = new AnalyticsViewModel
            {
                TotalRestaurants = totalRestaurants,
                TotalDishes = totalDishes,
                TotalUsers = totalUsers,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                LatestOrders = latestOrders
            };

            return View(analyticsViewModel);
        }


        // ===== Settings =====
       
        [HttpGet]
        public IActionResult Settings()
        {
            ViewBag.Active = "Settings";
            var settings = _context.SiteSettings.FirstOrDefault() ?? new SiteSetting();
            return View(settings);
        }

        // POST: Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Settings(SiteSetting model)
        {
            if (ModelState.IsValid)
            {
                var existing = _context.SiteSettings.FirstOrDefault();
                if (existing != null)
                {
                    existing.SiteName = model.SiteName;
                    existing.ContactEmail = model.ContactEmail;
                    existing.ContactPhone = model.ContactPhone;
                    existing.Address = model.Address;
                    existing.FooterText = model.FooterText;

                    _context.SiteSettings.Update(existing);
                }
                else
                {
                    _context.SiteSettings.Add(model);
                }

                _context.SaveChanges();
                TempData["Success"] = "Settings updated successfully!";
                return RedirectToAction("Settings");
            }

            return View(model);
        }
        public IActionResult ViewQuestions()
        {
            var questions = _context.AskQuestions
                            .OrderByDescending(q => q.SubmittedAt)
                            .ToList();
            return View(questions);
        }
        // GET: Admin/EditQuestion/5
        public IActionResult EditQuestion(int id)
        {
            var question = _context.AskQuestions.Find(id);
            if (question == null) return NotFound();
            return View(question);
        }

        // POST: Admin/EditQuestion/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditQuestion(AskQuestion updatedQuestion)
        {
            if (!ModelState.IsValid)
                return View(updatedQuestion);

            var question = _context.AskQuestions.Find(updatedQuestion.Id);
            if (question == null) return NotFound();

            question.Name = updatedQuestion.Name;
            question.Email = updatedQuestion.Email;
            question.ContactNumber = updatedQuestion.ContactNumber;
            question.Message = updatedQuestion.Message;
            _context.SaveChanges();

            return RedirectToAction("ViewQuestions");
        }

        // POST: Admin/DeleteQuestion/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteQuestion(int id)
        {
            var question = _context.AskQuestions.Find(id);
            if (question == null) return NotFound();

            _context.AskQuestions.Remove(question);
            _context.SaveChanges();

            return RedirectToAction("ViewQuestions");
        }

    }
}
