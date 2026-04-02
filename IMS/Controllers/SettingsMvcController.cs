using IMS.Data;
using IMS.Models;
using IMS.Models.Dtos;
using IMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;



namespace IMS.Controllers
{
    public class SettingsMvcController : Controller
    {
        private readonly AppDbContext _db;

        public SettingsMvcController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            ViewData["ActiveTab"] = "Account";

            // kontrollo a eshte user-i i kyqur
            var userIdStr = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);
            var user = _db.Users.Find(userId);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var vm = new AccountSettingsViewModel 
            {
                Name = user.Name ?? "",
                Email = user.Email ?? ""
            };

            return View(vm);
        }

        public IActionResult Preferences()
        {
            ViewData["ActiveTab"] = "Preferences";

            var lang = HttpContext.Session.GetString("Language") ?? "sq";
            ViewBag.Language = lang;

            return View();
        }

        public IActionResult ChangePassword()
        {
            ViewData["ActiveTab"] = "ChangePassword";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordDto dto)
        {
            ViewData["ActiveTab"] = "ChangePassword";

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Të dhënat nuk janë valide.";
                return RedirectToAction(nameof(ChangePassword));
            }

            int userId = int.Parse(userIdStr);
            var user = _db.Users.Find(userId);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var hasher = new PasswordHasher<User>();

            //  verifikim i password-it aktual 
            var verify = hasher.VerifyHashedPassword(
                user,
                user.Password,
                dto.CurrentPassword
            );

            if (verify == PasswordVerificationResult.Failed)
            {
                TempData["Error"] = "Fjalëkalimi aktual është i pasaktë!";
                return RedirectToAction(nameof(ChangePassword));
            }

            //  hash + ruajtje e password-it të ri
            user.Password = hasher.HashPassword(user, dto.NewPassword);
            _db.SaveChanges();

            TempData["PasswordSuccess"] = "Fjalëkalimi u ndryshua me sukses!";

            return RedirectToAction(nameof(ChangePassword));
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(AccountSettingsViewModel vm)
        {
            ViewData["ActiveTab"] = "Account";

            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(vm);

            int userId = int.Parse(userIdStr);
            var user = _db.Users.Find(userId);
            if (user == null)
                return RedirectToAction("Login", "Account");

            // Trim + ruajtje
            user.Name = vm.Name.Trim();

            _db.SaveChanges();

            // përditëso session që sidebar të ndryshojë menjëherë
            HttpContext.Session.SetString("UserName", user.Name ?? "User");

            // mesazh suksesi
            TempData["ProfileSuccess"] = "Të dhënat u ruajtën me sukses.";


            return RedirectToAction(nameof(Index));
        }

        // Delete my account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteMyAccount()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);
            var user = _db.Users.Find(userId);
            if (user == null)
                return RedirectToAction("Login", "Account");

            // (opsionale, por e sigurt) fshi foton lokale nëse nuk është default
            if (!string.IsNullOrEmpty(user.PhotoUrl) &&
                user.PhotoUrl.StartsWith("/images/users/") &&
                !user.PhotoUrl.Equals("/images/users/default.png"))
            {
                var path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    user.PhotoUrl.TrimStart('/')
                );

                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _db.Users.Remove(user);
            _db.SaveChanges();

            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Account");
        }


        // Dark/Light Theme
        [HttpPost]
        public IActionResult SetTheme(string theme)
        {
            if (theme != "light" && theme != "dark")
                theme = "light";

            HttpContext.Session.SetString("Theme", theme);

            return RedirectToAction("Preferences");
        }

        // CHANGE LANGUAGE
        [HttpPost]
        public IActionResult ChangeLanguage(string language)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdStr);
            var user = _db.Users.Find(userId);
            if (user == null)
                return RedirectToAction("Login", "Account");

            user.Language = language;
            _db.SaveChanges();

            HttpContext.Session.SetString("Language", language);

            return RedirectToAction("Preferences"); 
        }

        private const string DefaultPhotoPath = "/images/users/default.png";

        [HttpPost]
        public IActionResult SaveProfilePhoto(IFormFile PhotoFile, string PhotoUrl, bool RemovePhoto)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return Json(new { success = false, message = "Jo i kyçur" });

            int userId = int.Parse(userIdStr);
            var user = _db.Users.Find(userId);
            if (user == null)
                return Json(new { success = false, message = "User nuk u gjet" });

            // REMOVE PHOTO
            if (RemovePhoto)
            {
                user.PhotoUrl = DefaultPhotoPath;
                _db.SaveChanges();

                HttpContext.Session.SetString("PhotoUrl", DefaultPhotoPath);

                return Json(new
                {
                    success = true,
                    photoUrl = DefaultPhotoPath
                });
            }

            // Fshi foton e vjetër nëse ekziston dhe është lokale
            if (!string.IsNullOrEmpty(user.PhotoUrl) &&
                user.PhotoUrl.StartsWith("/images/users/") &&
                !user.PhotoUrl.Equals(DefaultPhotoPath, StringComparison.OrdinalIgnoreCase))
            {
                var oldPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    user.PhotoUrl.TrimStart('/')
                );

                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }


            // UPLOAD FILE
            if (PhotoFile != null && PhotoFile.Length > 0)
            {
                var ext = Path.GetExtension(PhotoFile.FileName).ToLower();
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                if (!allowed.Contains(ext))
                    return Json(new { success = false, message = "Format i pavlefshëm" });

                var fileName = $"user_{userId}_{Guid.NewGuid()}{ext}";
                var path = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/users",
                    fileName
                );

                Directory.CreateDirectory(
                    Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/users")
                );

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    PhotoFile.CopyTo(stream);
                }

                user.PhotoUrl = "/images/users/" + fileName;
            }

            // URL
            else if (!string.IsNullOrEmpty(PhotoUrl))
            {
                user.PhotoUrl = PhotoUrl;
            }

            if (string.IsNullOrEmpty(user.PhotoUrl))
            {
                user.PhotoUrl = "/images/users/default.png";
            }


            _db.SaveChanges();

            HttpContext.Session.SetString("PhotoUrl", user.PhotoUrl);


            return Json(new
            {
                success = true,
                photoUrl = user.PhotoUrl
            });
        }
    }
}
