using IMS.Data;
using IMS.Models;
using IMS.Models.Dtos;
using IMS.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly AppDbContext _db;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public AccountController(IUserService userService, AppDbContext db)
        {
            _userService = userService;
            _db = db;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Email ose fjalëkalim i pasaktë!");
                return View(dto);
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.Password,
                dto.Password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Email ose fjalëkalim i pasaktë!");
                return View(dto);
            }

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);


            HttpContext.Session.SetString(
                "PhotoUrl",
                string.IsNullOrEmpty(user.PhotoUrl)
                    ? "/images/users/default.png"
                    : user.PhotoUrl
            );

            HttpContext.Session.SetString(
                "Language",
                string.IsNullOrEmpty(user.Language) ? "sq" : user.Language
            );

            return RedirectToAction("Index", "Dashboard");
        }

        // LOGOUT
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // GET: /Account/Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            if (await _userService.EmailExists(dto.Email))
            {
                ModelState.AddModelError("Email", "Ky email ekziston tashmë!");
                return View(dto);
            }

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Role = "User",
                PhotoUrl = "/images/users/default.png",
                Language = "sq"
            };

            user.Password = _passwordHasher.HashPassword(user, dto.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // auto login pas register
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("Language", "sq");


            HttpContext.Session.SetString(
                "PhotoUrl",
                 string.IsNullOrEmpty(user.PhotoUrl)
                    ? "/images/users/default.png"
                    : user.PhotoUrl
            );

            return RedirectToAction("Index", "Dashboard");
        }

        // GET: /Account/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: /Account/ChangePassword
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login");

            int userId = int.Parse(userIdStr);
            var user = await _db.Users.FindAsync(userId);
            if (user == null)
                return RedirectToAction("Login");

            var verify = _passwordHasher.VerifyHashedPassword(
                user,
                user.Password,
                dto.CurrentPassword
            );

            if (verify == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Fjalëkalimi aktual është i pasaktë!";
                return View();
            }

            user.Password = _passwordHasher.HashPassword(user, dto.NewPassword);
            await _db.SaveChangesAsync();

            ViewBag.Success = "Passwordi u ndryshua me sukses!";
            return View();
        }

        // GET: /Account/ForgotPassword
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

            // Për siguri – gjithmonë vazhdo flow-n njësoj
            if (user == null)
            {
                // redirect fake për UX + security
                return RedirectToAction("ResetPassword");
            }

            user.PasswordResetToken = Guid.NewGuid().ToString();
            user.PasswordResetTokenExpiry = DateTime.UtcNow.AddMinutes(30);

            await _db.SaveChangesAsync();

            //  REDIRECT DIREKT te ResetPassword
            return RedirectToAction(
                "ResetPassword",
                new { token = user.PasswordResetToken }
            );
        }


        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login");

            var user = await _db.Users.FirstOrDefaultAsync(u =>
                u.PasswordResetToken == token &&
                u.PasswordResetTokenExpiry > DateTime.UtcNow
            );

            if (user == null)
                return RedirectToAction("Login");

            return View(new ResetPasswordDto { Token = token });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = await _db.Users.FirstOrDefaultAsync(u =>
                u.PasswordResetToken == dto.Token &&
                u.PasswordResetTokenExpiry > DateTime.UtcNow
            );

            if (user == null)
            {
                ModelState.AddModelError("", "Linku është i pavlefshëm ose ka skaduar.");
                return View(dto);
            }

            user.Password = _passwordHasher.HashPassword(user, dto.NewPassword);
            user.PasswordResetToken = null;
            user.PasswordResetTokenExpiry = null;

            await _db.SaveChangesAsync();

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);

            TempData["Success"] = "Fjalëkalimi u ndryshua me sukses!";
            return RedirectToAction("Index", "Dashboard");
        }
        

    }
}


