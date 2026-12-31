using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Admin")]
    [AutoValidateAntiforgeryToken]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db) { _db = db; }

        public IActionResult Products()
        {
            var products = _db.Products.Include(p => p.Category)
                .Where(p => !p.IsRemoved).OrderBy(p => p.Name).ToList();
            return View(products);
        }

        // טופס אחד להוספה (id = 0) ולעריכה
        [HttpGet]
        public IActionResult ProductForm(int id)
        {
            Product? product = id == 0 ? new Product()
                : _db.Products.FirstOrDefault(p => p.Id == id && !p.IsRemoved);
            if (product == null) return NotFound();

            LoadCategories();
            return View(product);
        }

        [HttpPost]
        public IActionResult ProductForm(Product input)
        {
            if (!_db.Categories.Any(c => c.Id == input.CategoryId))
                ModelState.AddModelError("CategoryId", "Choose a category.");

            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(input);
            }

            Product? product = input.Id == 0 ? new Product()
                : _db.Products.FirstOrDefault(p => p.Id == input.Id && !p.IsRemoved);
            if (product == null) return NotFound();

            // מעתיקים רק את השדות שמותר לשנות בטופס
            product.Name = input.Name;
            product.CategoryId = input.CategoryId;
            product.Description = input.Description;
            product.Specifications = input.Specifications;
            product.ImageUrl = input.ImageUrl;
            product.Price = input.Price;
            product.Stock = input.Stock;

            if (input.Id == 0) _db.Products.Add(product);
            _db.SaveChanges();

            TempData["Message"] = "Product saved.";
            return RedirectToAction("Products");
        }

        [HttpPost]
        public IActionResult ToggleHidden(int id)
        {
            Product? product = _db.Products.Find(id);
            if (product == null) return NotFound();
            product.IsHidden = !product.IsHidden;
            _db.SaveChanges();
            return RedirectToAction("Products");
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            Product? product = _db.Products.Find(id);
            if (product == null) return NotFound();
            product.IsRemoved = true;
            _db.SaveChanges();
            TempData["Message"] = "Product removed.";
            return RedirectToAction("Products");
        }

        public IActionResult Categories()
        {
            ViewBag.Counts = _db.Products.Where(p => !p.IsRemoved)
                .GroupBy(p => p.CategoryId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionary(x => x.Key, x => x.Count);
            return View(_db.Categories.ToList());
        }

        // id = 0 מוסיף קטגוריה, אחרת משנה שם
        [HttpPost]
        public IActionResult SaveCategory(int id, string? name)
        {
            name = name?.Trim() ?? "";
            if (name.Length < 2 || name.Length > 50)
                TempData["Error"] = "Name must be 2 to 50 characters.";
            else if (_db.Categories.Any(c => c.Id != id && c.Name.ToLower() == name.ToLower()))
                TempData["Error"] = "This category already exists.";
            else
            {
                Category? category = id == 0 ? new Category() : _db.Categories.Find(id);
                if (category == null) return NotFound();
                category.Name = name;
                if (id == 0) _db.Categories.Add(category);
                _db.SaveChanges();
                TempData["Message"] = "Category saved.";
            }
            return RedirectToAction("Categories");
        }

        [HttpPost]
        public IActionResult DeleteCategory(int id)
        {
            Category? category = _db.Categories.Find(id);
            if (category == null) return NotFound();

            var products = _db.Products.Where(p => p.CategoryId == id).ToList();
            int active = products.Count(p => !p.IsRemoved);

            if (active > 0)
                TempData["Error"] = $"{category.Name} still has {active} products. Move or remove them first.";
            else if (_db.Categories.Count() <= 4)
                TempData["Error"] = "The store needs at least four categories. Add a new one first.";
            else
            {
                // מוצרים שהוסרו נשארים במסד בשביל היסטוריית ההזמנות, ולכן מעבירים אותם
                var other = _db.Categories.First(c => c.Id != id);
                foreach (var p in products) p.CategoryId = other.Id;

                _db.Categories.Remove(category);
                _db.SaveChanges();   // ההעברה והמחיקה נשמרות יחד
                TempData["Message"] = "Category deleted.";
            }
            return RedirectToAction("Categories");
        }
        [HttpPost]
        public IActionResult AddStock(int id, int amount)
        {
            if (amount < 1 || amount > 10000)
                return BadRequest(new { message = "Enter a quantity between 1 and 10000." });

            int updated = _db.Products
                .Where(p => p.Id == id && !p.IsRemoved && p.Stock + amount <= 10000)
                .ExecuteUpdate(s => s.SetProperty(p => p.Stock, p => p.Stock + amount));

            if (updated == 0)
                return BadRequest(new { message = "Stock can't exceed 10000 units." });

            int stock = _db.Products.Where(p => p.Id == id).Select(p => p.Stock).First();
            return Json(new { stock });
        }
        private void LoadCategories()
        {
            ViewBag.Categories = new SelectList(_db.Categories.ToList(), "Id", "Name");
        }

        // דף אחד: טופס + רשימת ההנחות. id = 0 פותח טופס ריק
        [HttpGet]
        public IActionResult Discount(int id)
        {
            var vm = new DiscountViewModel();
            Product? p = _db.Products.FirstOrDefault(x => x.Id == id && !x.IsRemoved);
            if (p != null)
            {
                vm.Id = p.Id;
                vm.Percent = p.DiscountPercent;
                vm.Start = p.DiscountStart;
                vm.End = p.DiscountEnd;
            }
            LoadDiscountData();
            return View(vm);
        }

        [HttpPost]
        public IActionResult Discount(DiscountViewModel vm)
        {
            Product? p = _db.Products.FirstOrDefault(x => x.Id == vm.Id && !x.IsRemoved);
            if (p == null) ModelState.AddModelError("Id", "Choose a product.");

            if (vm.Start != null && vm.End != null)
            {
                int days = vm.End.Value.DayNumber - vm.Start.Value.DayNumber + 1;
                if (days < 1)
                    ModelState.AddModelError("End", "End date is before the start date.");
                else if (days > 7)
                    ModelState.AddModelError("End", "A discount can last at most 7 days.");
                else if (vm.End < DateOnly.FromDateTime(DateTime.Today))
                    ModelState.AddModelError("End", "End date is in the past.");
            }

            if (!ModelState.IsValid)
            {
                LoadDiscountData();
                return View(vm);
            }

            p!.DiscountPercent = vm.Percent;
            p.DiscountStart = vm.Start;
            p.DiscountEnd = vm.End;
            _db.SaveChanges();

            TempData["Message"] = "Discount saved.";
            return RedirectToAction("Discount", new { id = 0 });
        }

        [HttpPost]
        public IActionResult RemoveDiscount(int id)
        {
            Product? p = _db.Products.Find(id);
            if (p == null) return NotFound();

            p.DiscountPercent = null;
            p.DiscountStart = null;
            p.DiscountEnd = null;
            _db.SaveChanges();
            return RedirectToAction("Discount", new { id = 0 });
        }

        private void LoadDiscountData()
        {
            var products = _db.Products.Where(p => !p.IsRemoved).OrderBy(p => p.Name).ToList();
            ViewBag.Products = new SelectList(products, "Id", "Name");
            ViewBag.Discounted = products.Where(p => p.DiscountPercent != null).ToList();
        }

        public IActionResult Dashboard()
        {
            var orders = _db.Orders.OrderByDescending(o => o.Id).ToList();
            return View(new DashboardViewModel
            {
                Revenue = orders.Sum(o => o.Total),
                OrderCount = orders.Count,
                CustomerCount = _db.Users.Count(u => u.Role == "Customer"),
                RecentOrders = orders.Take(4).ToList(),
                LowStock = _db.Products.Where(p => !p.IsRemoved && p.Stock < 8)
                                       .OrderBy(p => p.Stock).ToList()
            });
        }

        public IActionResult Orders() =>
            View(_db.Orders.Include(o => o.Items).OrderByDescending(o => o.Id).ToList());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            var statuses = new[] { "Pending", "Processing", "Shipped", "Delivered" };
            int step = Array.IndexOf(statuses, status);
            if (step < 0) return BadRequest("Unknown status.");

            var order = _db.Orders.Find(id);
            if (order == null) return NotFound();

            // תאריך לכל שלב שהושג, וניקוי שלבים שאחריו
            order.Status = status;
            order.ProcessingAt = step >= 1 ? order.ProcessingAt ?? DateTime.Now : null;
            order.ShippedAt = step >= 2 ? order.ShippedAt ?? DateTime.Now : null;
            order.DeliveredAt = step >= 3 ? order.DeliveredAt ?? DateTime.Now : null;
            _db.SaveChanges();

            return RedirectToAction("Orders");
        }

        public IActionResult Customers()
        {
            var orders = _db.Orders.ToList();
            var rows = _db.Users.Where(u => u.Role == "Customer").OrderBy(u => u.FirstName).ToList()
                .Select(u => new CustomerRow
                {
                    User = u,
                    OrderCount = orders.Count(o => o.UserId == u.Id),
                    Total = orders.Where(o => o.UserId == u.Id).Sum(o => o.Total)
                }).ToList();
            return View(rows);
        }

        public IActionResult CustomerOrders(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == id && u.Role == "Customer");
            if (user == null) return NotFound();

            ViewData["Customer"] = $"{user.FirstName} {user.LastName}";
            return View(_db.Orders.Include(o => o.Items).Where(o => o.UserId == id)
                                  .OrderByDescending(o => o.Id).ToList());
        }
    }
}