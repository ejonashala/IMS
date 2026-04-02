using IMS.Data;
using IMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IMS.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;

        public DashboardController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            //kontrollo session
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);
            var user = _db.Users.Find(userId);

            ViewBag.UserName = user?.Name ?? "User";
            ViewBag.PhotoUrl = user?.PhotoUrl ?? "/images/users/user.png";

            var last24Hours = DateTime.UtcNow.AddHours(-24);

            var latestProductsQuery = _db.Products
                .Where(p => p.CreatedAt >= last24Hours);

            var vm = new DashboardViewModel
            {
                TotalProducts = _db.Products.Count(),
                TotalUsers = _db.Users.Count(),
                LowStock = _db.Products.Count(p => p.Stock < 11),

                LatestProducts = latestProductsQuery.ToList(),
                ProductsLast24Hours = latestProductsQuery.Count()
            };
            return View(vm);
        }
    }
}
