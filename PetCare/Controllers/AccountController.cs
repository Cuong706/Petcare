using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PetCare.Data;
using PetCare.Models;
using PetCare.Models.ViewModels;
using System.Security.Claims;

namespace PetCare.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }
        // Xử lý phương thức đăng ký
        [HttpPost]
        [AllowAnonymous]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var hasher = new PasswordHasher<User>();

            var user = new User
            {
                UserName = model.UserName,
                Role = "User"  // Mặc định là User
            };

            user.PasswordHash = hasher.HashPassword(user, model.Password);

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Kiểm tra model.Password có null không
            if (string.IsNullOrEmpty(model.UserName) || string.IsNullOrEmpty(model.Password))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ thông tin");
                return View(model);
            }

            var user = _context.Users
                .FirstOrDefault(u => u.UserName == model.UserName);

            if (user == null)
            {
                ModelState.AddModelError("", "Sai tài khoản");
                return View(model);
            }

            // Kiểm tra triệt để hơn
            if (string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                ModelState.AddModelError("", "Tài khoản không hợp lệ. Vui lòng liên hệ quản trị viên.");
                return View(model);
            }

            var hasher = new PasswordHasher<User>();

            // Đảm bảo không có tham số nào null
            var hashedPassword = user.PasswordHash ?? string.Empty;
            var providedPassword = model.Password ?? string.Empty;

            var result = hasher.VerifyHashedPassword(user, hashedPassword, providedPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Sai mật khẩu");
                return View(model);
            }

            // Tạo claims
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
        new Claim(ClaimTypes.Role, user.Role ?? "User")
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            if (user.Role == "Admin")
                return RedirectToAction("Index", "Admin");

            return RedirectToAction("Index", "Home");
        }

        // Đăng xuất
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
        // Các action đăng nhập, đăng ký, đăng xuất

    }
}
