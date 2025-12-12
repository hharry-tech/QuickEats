using Microsoft.AspNetCore.Mvc;
using quickeats.Models;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace quickeats.Controllers
{
    public class RiderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RiderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===== Rider Login =====
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("RiderEmail") != null)
                return RedirectToAction("Dashboard");

            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var rider = _context.RiderUsers.FirstOrDefault(r => r.Email == email && r.Password == password);
            if (rider != null)
            {
                HttpContext.Session.SetString("RiderEmail", rider.Email);
                HttpContext.Session.SetString("RiderName", rider.FullName);
                TempData["LoginSuccess"] = "✅ Welcome, " + rider.FullName + "!";
                return RedirectToAction("Dashboard");
            }

            ViewBag.LoginError = "❌ Invalid email or password!";
            return View();
        }

        // ===== Rider Dashboard =====
        public IActionResult Dashboard()
        {
            if (!IsRiderLoggedIn()) return RedirectToAction("Login");

            // Example stats for dashboard (update with real DB queries)
            var riderEmail = HttpContext.Session.GetString("RiderEmail");
            var rider = _context.RiderUsers.FirstOrDefault(r => r.Email == riderEmail);

            ViewBag.TotalDeliveries = rider?.TotalDeliveries ?? 0;
            ViewBag.TotalEarnings = rider?.TotalEarnings ?? 0;

            return View();
        }

        // ===== Active Orders =====
        public IActionResult ActiveOrders()
        {
            if (!IsRiderLoggedIn()) return RedirectToAction("Login");

            var riderEmail = HttpContext.Session.GetString("RiderEmail");
            var rider = _context.RiderUsers.FirstOrDefault(r => r.Email == riderEmail);

            var orders = _context.Orders
                .Where(o => o.RiderId == rider.Id && o.Status == "Active")
                .ToList();

            return View(orders);
        }

        // ===== Completed Orders =====
        public IActionResult CompletedOrders()
        {
            if (!IsRiderLoggedIn()) return RedirectToAction("Login");

            var riderEmail = HttpContext.Session.GetString("RiderEmail");
            var rider = _context.RiderUsers.FirstOrDefault(r => r.Email == riderEmail);

            var orders = _context.Orders
                .Where(o => o.RiderId == rider.Id && o.Status == "Completed")
                .ToList();

            return View(orders);
        }

        // ===== Earnings =====
        public IActionResult Earnings()
        {
            var riderEmail = HttpContext.Session.GetString("RiderEmail");
            if (string.IsNullOrEmpty(riderEmail))
                return RedirectToAction("Login");

            var rider = _context.RiderUsers.FirstOrDefault(r => r.Email == riderEmail);
            if (rider == null)
                return RedirectToAction("Login");

            var completedOrders = _context.Orders
                .Where(o => o.RiderId == rider.Id && o.Status == "Completed")
                .ToList();

            var viewModel = new RiderEarningsViewModel
            {
                TotalDeliveries = completedOrders.Count,
                TotalEarnings = completedOrders.Sum(o => o.TotalAmount),
                RecentOrders = completedOrders.OrderByDescending(o => o.DeliveredAt).Take(10).ToList()
            };

            return View(viewModel);
        }


        // ===== Profile =====
        public IActionResult Profile()
        {
            if (!IsRiderLoggedIn()) return RedirectToAction("Login");

            var riderEmail = HttpContext.Session.GetString("RiderEmail");
            var rider = _context.RiderUsers.FirstOrDefault(r => r.Email == riderEmail);

            return View(rider);
        }

        [HttpPost]
        public IActionResult UpdateProfile(RiderUser updatedRider)
        {
            if (!IsRiderLoggedIn()) return RedirectToAction("Login");

            var riderEmail = HttpContext.Session.GetString("RiderEmail");
            var rider = _context.RiderUsers.FirstOrDefault(r => r.Email == riderEmail);

            if (rider != null)
            {
                rider.FullName = updatedRider.FullName;
                rider.Phone = updatedRider.Phone;
                rider.VehicleType = updatedRider.VehicleType;
                rider.VehicleNumber = updatedRider.VehicleNumber;

                _context.SaveChanges();
                TempData["ProfileSuccess"] = "✅ Profile updated successfully!";
            }

            return RedirectToAction("Profile");
        }

        // ===== Logout =====
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ===== Helper =====
        private bool IsRiderLoggedIn()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("RiderEmail"));
        }
    }
}
