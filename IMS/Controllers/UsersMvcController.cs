using IMS.Data;
using IMS.Models;
using IMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IMS.Controllers
{
    public class UsersMvcController : Controller
    {
        private readonly AppDbContext _db;

        private bool IsManager()
        {
            return HttpContext.Session.GetString("UserRole") == "Manager";
        }


        public UsersMvcController(AppDbContext db)
        {
            _db = db;
        }

        // LIST
        public IActionResult Index(string search)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var users = _db.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                users = users.Where(u =>
                    u.Name.Contains(search) ||
                    u.Email.Contains(search) ||
                    u.Id.ToString().Contains(search)
                );
            }

            ViewBag.Search = search;

            return View(users.ToList());
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var user = _db.Users.Find(id);
            if (user == null)
                return NotFound();

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            return PartialView(model);
        }


        // EDIT POST
        [HttpPost]
        public IActionResult Edit(EditUserViewModel model)
        {
            if (!IsManager())
                return Json(new { success = false });

            if (!ModelState.IsValid)
                return PartialView(model);

            var user = _db.Users.Find(model.Id);
            if (user == null)
                return NotFound();

            // Email nuk preket
            user.Name = model.Name;

            if (string.IsNullOrEmpty(user.PhotoUrl))
            {
                user.PhotoUrl = "/images/users/default.png";
            }

            _db.SaveChanges();

            /* rifresko session vetëm nëse po editon veten */
            var loggedUserIdStr = HttpContext.Session.GetString("UserId");

            if (!string.IsNullOrEmpty(loggedUserIdStr) &&
                loggedUserIdStr == user.Id.ToString())
            {
                HttpContext.Session.SetString("UserName", user.Name);
            }

            return Json(new { success = true });

        }

        // DELETE GET
        public IActionResult Delete(int id)
        {
            if (!IsManager())
                return RedirectToAction("AccessDenied", "Account");

            var user = _db.Users.Find(id);
            if (user == null) return NotFound();

            var loggedUserIdStr = HttpContext.Session.GetString("UserId");

            ViewBag.IsSelfDelete =
            !string.IsNullOrEmpty(loggedUserIdStr) &&
            loggedUserIdStr == user.Id.ToString();

            return PartialView(user);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsManager())
                return Json(new { success = false });

            var user = _db.Users.Find(id);
            if (user == null)
                return Json(new { success = true });

            var loggedUserIdStr = HttpContext.Session.GetString("UserId");
            bool isSelfDelete =
                !string.IsNullOrEmpty(loggedUserIdStr) &&
                loggedUserIdStr == user.Id.ToString();

            _db.Users.Remove(user);
            _db.SaveChanges();

            if(isSelfDelete)
            {
                HttpContext.Session.Clear();
                return Json(new
                {
                    success = true,
                    redirect = "/Account/Login"
                });
            }

            return Json(new { success = true });
        }
    }
}
