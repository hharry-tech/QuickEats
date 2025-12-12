using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using quickeats.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace quickeats.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _logger = logger;
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var restaurants = _context.Restaurants
                .Take(5)  // get 5 popular restaurants
                .ToList();

            return View(restaurants);
        }
        public IActionResult RestaurantDetails(int id)
        {
            var restaurant = _context.Restaurants.FirstOrDefault(r => r.Id == id);

            if (restaurant == null)
                return NotFound();

            var dishes = _context.Dishes.Where(d => d.RestaurantId == id).ToList();

            var viewModel = new RestaurantMenuViewModel
            {
                Restaurant = restaurant,
                Dishes = dishes
            };

            return View("RestaurantMenu", viewModel);
        }



        public IActionResult About()
        {
            var stats = new
            {
                HappyCustomers = _context.Users.Count(),          // total registered users
                AwardsWon = _context.RestaurantUsers.Count(),     // total restaurants as "awards" placeholder
                HoursWorked = _context.Orders.Count() * 1,       // placeholder, 1 hour per order
                ServicesDone = _context.Orders.Count()           // total orders
            };

            return View(stats);
        }

        public IActionResult Gallery() => View();
        // Voice/text search
        public IActionResult Search(string query)
        {
            var results = _context.Restaurants
                           .Where(r => r.Name.Contains(query))
                           .ToList();

            return View("RestaurantList", results);
        }

        public IActionResult Deliveryboy() => View();
        public IActionResult Blogs()
        {
            var blogs = _context.Blogs
                .OrderByDescending(b => b.CreatedAt)
                .ToList();
            return View(blogs);
        }


        public IActionResult DetailBlog(int id)
        {
            // Find the selected blog post
            var blog = _context.Blogs.FirstOrDefault(b => b.BlogId == id);
            if (blog == null)
            {
                return NotFound();
            }

            // Get popular blogs (exclude the current one)
            var popularBlogs = _context.Blogs
                .Where(b => b.BlogId != id)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToList();

            // Create the view model
            var model = new BlogDetailViewModel
            {
                Blog = blog,
                PopularBlogs = popularBlogs,
                Author = string.IsNullOrEmpty(blog.Author) ? "Admin" : blog.Author
            };

            // Send data to the DetailBlog view
            return View(model);
        }






        public IActionResult Dini() => View();
        public IActionResult Faq() => View();

        // GET: Order page
        [HttpGet]
        public IActionResult Order(int dishId, int restaurantId)
        {
            var dish = _context.Dishes.FirstOrDefault(d => d.Id == dishId && d.RestaurantId == restaurantId);
            var restaurant = _context.Restaurants.FirstOrDefault(r => r.Id == restaurantId);

            if (dish == null || restaurant == null)
                return NotFound();

            var model = new Order
            {
                RestaurantId = restaurantId,
                RestaurantName = restaurant.Name,
                DishId = dishId,
                DishName = dish.Name,
                DishPrice = dish.Price,
                Quantity = 1,
                OrderDate = DateTime.Now
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Order(Order model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.TotalPrice = model.DishPrice * model.Quantity;
            model.OrderDate = DateTime.Now;

            _context.Orders.Add(model);
            _context.SaveChanges();

            TempData["SuccessMessage"] = $"✅ Order placed! Total: ₹{model.TotalPrice}";
            return RedirectToAction("OrderConfirmation", new { id = model.Id });
        }

        [HttpGet]
        public IActionResult OrderConfirmation(int id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
                return NotFound();

            return View(order);
        }


        // GET: Track Order page
        [HttpGet]
        public IActionResult TrackOrder(int? id)
        {
            if (id == null)
            {
                return View(); // empty form
            }

            var order = _context.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                ViewBag.Error = "Order not found!";
                return View();
            }

            return View(order);
        }


        public IActionResult Track()
        {
            return View();
        }

        public IActionResult Restaurantmanu1() => View();
        public IActionResult Partnerwithus() => View();

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginPageViewModel());
        }

        [HttpPost]
        public IActionResult Login(LoginPageViewModel model)
        {
            if (string.IsNullOrEmpty(model.LoginEmail) || string.IsNullOrEmpty(model.LoginPassword))
            {
                TempData["LoginError"] = "Please enter both email and password.";
                return RedirectToAction("Login");
            }

            var user = _context.Users.FirstOrDefault(u =>
                u.Email == model.LoginEmail && u.Password == model.LoginPassword);

            if (user == null)
            {
                TempData["LoginError"] = "Invalid email or password.";
                return RedirectToAction("Login");
            }

            HttpContext.Session.SetString("UserFullName", user.FullName);
            HttpContext.Session.SetString("UserEmail", user.Email);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SignUp(LoginPageViewModel model)
        {
            if (string.IsNullOrEmpty(model.FullName) ||
                string.IsNullOrEmpty(model.SignUpEmail) ||
                string.IsNullOrEmpty(model.SignUpPassword))
            {
                TempData["SignUpError"] = "Please fill all fields.";
                return RedirectToAction("Login");
            }

            var existing = _context.Users.FirstOrDefault(u => u.Email == model.SignUpEmail);
            if (existing != null)
            {
                TempData["SignUpError"] = "Email already registered.";
                return RedirectToAction("Login");
            }

            var newUser = new User
            {
                FullName = model.FullName,
                Email = model.SignUpEmail,
                Password = model.SignUpPassword // Hash this in production
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            HttpContext.Session.SetString("UserFullName", newUser.FullName);
            HttpContext.Session.SetString("UserEmail", newUser.Email);

            return RedirectToAction("Index");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Cart()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AdminLogin(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var admin = _context.AdminUsers.FirstOrDefault(a => a.Email == model.Email);
                if (admin != null && admin.PasswordHash == model.Password)
                {
                    HttpContext.Session.SetString("AdminEmail", admin.Email);
                    return RedirectToAction("Dashboard", "Admin");
                }

                ViewBag.Error = "Invalid email or password";
            }

            return View(model);
        }

        public IActionResult Restaurant()
        {
            var restaurants = _context.Restaurants.ToList();
            return View(restaurants);
        }


        public IActionResult Review()
        {
            var reviews = _context.Reviews.OrderByDescending(r => r.CreatedAt).ToList();
            return View(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitReview(Review model, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image != null && Image.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads/reviews");
                    Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(Image.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Image.CopyToAsync(stream);
                    }

                    model.ImagePath = "/uploads/reviews/" + uniqueFileName;
                }

                model.CreatedAt = DateTime.Now;
                _context.Reviews.Add(model);
                await _context.SaveChangesAsync();

                TempData["ReviewSuccess"] = "Thank you for your review!";
                return RedirectToAction("Review");
            }

            var reviews = _context.Reviews.OrderByDescending(r => r.CreatedAt).ToList();
            return View("Review", reviews);
        }

        // GET: Contact Page
        // GET: Contact Page
        [HttpGet]
        public IActionResult Contact()
        {
            var viewModel = new ContactPageViewModel
            {
                Restaurants = _context.Restaurants.ToList()
            };
            return View(viewModel);
        }

        // POST: Ask Question
        [HttpPost]
        public IActionResult SubmitQuestion([Bind(Prefix = "AskQuestion")] AskQuestion ask)
        {
            var viewModel = new ContactPageViewModel
            {
                AskQuestion = ask,
                Reservation = new Reservation(),
                Restaurants = _context.Restaurants.ToList()
            };

            if (ModelState.IsValid)
            {
                _context.AskQuestions.Add(ask);
                _context.SaveChanges();

                ViewBag.QuestionSuccess = "✅ Your message was sent successfully!";
                ModelState.Clear();
                viewModel.AskQuestion = new AskQuestion();
            }

            return View("Contact", viewModel);
        }

        // POST: Submit Reservation
        [HttpPost("Contact/SubmitReservation")]
        public IActionResult SubmitReservation([Bind(Prefix = "Reservation")] Reservation reservation)


        {
            if (ModelState.IsValid)
            {
                _context.Reservations.Add(reservation);
                _context.SaveChanges();
                TempData["ReserveSuccess"] = "✅ Your table has been reserved successfully!";
                return RedirectToAction("Contact");
            }

            var viewModel = new ContactPageViewModel
            {
                Restaurants = _context.Restaurants.ToList(),
                Reservation = reservation ?? new Reservation(),
                AskQuestion = new AskQuestion()
            };

            return View("Contact", viewModel);
        }



        [HttpGet("/restaurant/{id}")]
        public IActionResult RestaurantMenu(int id)
        {
            // 1️⃣ Fetch the restaurant
            var restaurant = _context.Restaurants.FirstOrDefault(r => r.Id == id);
            if (restaurant == null)
            {
                return NotFound();
            }

            // 2️⃣ Fetch dishes
            var dishes = _context.Dishes
                          .Where(d => d.RestaurantId == id)
                          .ToList();

            // 3️⃣ Fetch reviews
            var reviews = _context.Reviews
                           .Where(r => r.RestaurantId == id)
                           .ToList();

            // 4️⃣ Fetch featured restaurants
            var featuredRestaurants = _context.Restaurants
                .OrderBy(r => Guid.NewGuid())  // randomize
                .Take(3)
                .ToList();

            // 5️⃣ Fetch gallery images
            var galleryImages = _context.Gallery
                    .Where(g => g.RestaurantId == restaurant.Id)
                    .ToList();


            // 6️⃣ Build ViewModel
            var viewModel = new RestaurantMenuViewModel
            {
                Restaurant = restaurant,
                Dishes = dishes,
                Reviews = reviews,                       // now reviews exists
                FeaturedRestaurants = featuredRestaurants,
                GalleryImages = galleryImages
            };

            return View("~/Views/Home/RestaurantMenu.cshtml", viewModel);
        }



        [HttpPost]
        public IActionResult SubmitReservation(ContactPageViewModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Reservations.Add(model.Reservation);
                _context.SaveChanges();

                TempData["ReserveSuccess"] = "Your reservation has been made!";
            }

            return RedirectToAction("Contact");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
