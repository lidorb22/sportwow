using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
using System.Security.Claims;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class CartController : Controller
    {
        private readonly AppDbContext _db;
        private readonly CartService _cart;

        private readonly OrderService _orders;
        public CartController(AppDbContext db, CartService cart, OrderService orders)
        { _db = db; _cart = cart; _orders = orders; }

        public IActionResult Drawer() => DrawerResult(null);

        [HttpPost]
        public IActionResult Add(int productId) => Change(productId, _cart.GetQuantity(productId) + 1);

        [HttpPost]
        public IActionResult Update(int productId, int quantity) => Change(productId, quantity);

        private IActionResult Change(int productId, int quantity)
        {
            Product? p = _db.Products.Find(productId);
            bool available = p != null && !p.IsHidden && !p.IsRemoved;

            if (quantity > 0 && (!available || quantity > p!.Stock))
                return DrawerResult("Not enough stock for this product.");

            _cart.SetQuantity(productId, quantity);
            return DrawerResult(null);
        }

        private IActionResult DrawerResult(string? error)
        {
            if (error != null) Response.StatusCode = 400;
            ViewData["CartError"] = error;
            return PartialView("_CartDrawer", _cart.GetItems());
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private List<CartItem> CheckoutItems(int? productId)
        {
            if (productId == null) return _cart.GetItems();

            Product? p = _db.Products.FirstOrDefault(x => x.Id == productId && !x.IsHidden && !x.IsRemoved);
            return p == null ? new()
                : new() { new CartItem { ProductId = p.Id, Product = p, Quantity = 1 } };
        }

        private static decimal TotalOf(List<CartItem> items) =>
            items.Sum(i => Math.Round(i.Product!.CurrentPrice, 2) * i.Quantity);

        private IActionResult BackToShop()
        {
            TempData["Error"] = "There are no items to check out.";
            return RedirectToAction("Index", "Products");
        }

        [RequireHttps, Authorize(Roles = "Customer")]
        public IActionResult Checkout(int? productId)
        {
            var items = CheckoutItems(productId);
            if (items.Count == 0) return BackToShop();

            var user = _db.Users.Find(CurrentUserId)!;
            return View(new CheckoutViewModel
            {
                CheckoutId = Guid.NewGuid(),
                ProductId = productId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Items = items,
                ShownTotal = TotalOf(items)
            });
        }

        [HttpPost, RequireHttps, Authorize(Roles = "Customer")]
        public IActionResult Checkout(CheckoutViewModel vm)
        {
            // רענון או לחיצה כפולה: ההזמנה כבר קיימת
            var existing = _orders.Find(CurrentUserId, vm.CheckoutId);
            if (existing != null) return RedirectToAction("Success", new { id = existing.Id });

            vm.Items = CheckoutItems(vm.ProductId);
            if (vm.Items.Count == 0) return BackToShop();

            // השרת בודק ומחשב הכל מחדש
            foreach (var item in vm.Items)
            {
                var p = item.Product!;
                if (p.IsHidden || p.IsRemoved || item.Quantity > p.Stock)
                    ModelState.AddModelError("", $"{p.Name} is no longer available in the requested quantity.");
            }

            decimal total = TotalOf(vm.Items);
            if (total != vm.ShownTotal)
            {
                ModelState.AddModelError("", "Your order has changed. Review the new total and confirm again.");
                ModelState.Remove(nameof(vm.ShownTotal));
                vm.ShownTotal = total;
            }

            if (!ModelState.IsValid) return View(vm);

            if (vm.PaymentResult == "failure")
                return RedirectToAction("Failure", new { productId = vm.ProductId });

            var order = _orders.Place(CurrentUserId, vm, vm.Items);
            if (order == null)
            {
                ModelState.AddModelError("", "We couldn't complete the order. Check the stock and try again.");
                return View(vm);
            }
            return RedirectToAction("Success", new { id = order.Id });
        }

        [Authorize(Roles = "Customer")]
        public IActionResult Success(int id)
        {
            var order = _db.Orders.FirstOrDefault(o => o.Id == id && o.UserId == CurrentUserId);
            return order == null ? NotFound() : View(order);
        }

        [Authorize(Roles = "Customer")]
        public IActionResult Failure(int? productId) => View(productId);
    }
}