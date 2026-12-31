using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModel;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;
        private readonly PasswordHasher<AppUser> _hasher = new();

        private readonly CartService _cart;
        public AccountController(AppDbContext db, CartService cart) { _db = db; _cart = cart; }

        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            string email = vm.Email.Trim().ToLower();
            if (_db.Users.Any(u => u.Email == email))
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(vm);
            }

            AppUser user = new AppUser { FirstName = vm.FirstName, LastName = vm.LastName, Email = email };
            user.PasswordHash = _hasher.HashPassword(user, vm.Password);
            _db.Users.Add(user);
            _db.SaveChanges();

            await SignIn(user);
            return RedirectToAction("Index", "Products");
        }

        [HttpGet]
        public IActionResult Login() => View(new LoginViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl)
        {
            if (!ModelState.IsValid) return View(vm);

            string email = vm.Email.Trim().ToLower();
            AppUser? user = _db.Users.FirstOrDefault(u => u.Email == email);

            if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, vm.Password)
                    == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Wrong email or password.");
                return View(vm);
            }

            await SignIn(user, vm.RememberMe);
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Products");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Products");
        }

        public IActionResult AccessDenied()
        {
            Response.StatusCode = 403;
            return View();
        }

        // ה-claims הם הפרטים שנשמרים בתוך ה-Cookie
        private async Task SignIn(AppUser user, bool remember = false)
        {
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.FirstName),
        new Claim(ClaimTypes.Role, user.Role)
    };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = remember });   // זה השינוי

            if (user.Role == "Customer") _cart.MergeGuestCart(user.Id);
        }
    }
}