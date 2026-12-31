using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;
using WebApplication1.ViewModel;
using Microsoft.AspNetCore.Authorization;

namespace WebApplication1.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) { _db = db; }

        public IActionResult Index(CatalogViewModel vm)
        {
            // רק מוצרים שלא הוסתרו ולא הוסרו
            IQueryable<Product> visible = _db.Products
                .Include(p => p.Category)
                .Where(p => !p.IsHidden && !p.IsRemoved);
            IQueryable<Product> query = visible;

            if (!string.IsNullOrWhiteSpace(vm.Search))
            {
                string term = $"%{vm.Search.Trim()}%";
                query = query.Where(p =>
                    EF.Functions.Like(p.Name, term) ||
                    EF.Functions.Like(p.Category!.Name, term) ||
                    EF.Functions.Like(p.Description, term) ||
                    EF.Functions.Like(p.Specifications, term));
            }

            if (!string.IsNullOrEmpty(vm.Category))
                query = query.Where(p => p.Category!.Name == vm.Category);

            // שולפים מהמסד, ואת המחיר המחושב מסננים בזיכרון
            IEnumerable<Product> results = query.ToList();

            if (vm.MinPrice < 0 || vm.MaxPrice < 0 || vm.MinPrice > vm.MaxPrice)
            {
                vm.ErrorMessage = "Invalid price range.";
            }
            else
            {
                if (vm.MinPrice != null) results = results.Where(p => p.CurrentPrice >= vm.MinPrice);
                if (vm.MaxPrice < 200) results = results.Where(p => p.CurrentPrice <= vm.MaxPrice);  // 200 = בלי הגבלה
            }

            if (vm.InStockOnly) results = results.Where(p => p.Stock > 0);
            if (vm.OnSaleOnly) results = results.Where(p => p.IsOnSale);

            if (vm.SortBy == "price_asc") results = results.OrderBy(p => p.CurrentPrice);
            else if (vm.SortBy == "price_desc") results = results.OrderByDescending(p => p.CurrentPrice);
            else results = results.OrderBy(p => p.Name);

            // כמה יחידות נמכרו מכל מוצר
            var sold = _db.OrderItems
                .GroupBy(i => i.ProductId)
                .Select(g => new { ProductId = g.Key, Total = g.Sum(i => i.Quantity) })
                .ToDictionary(x => x.ProductId, x => x.Total);

            var list = results.ToList();
            foreach (var p in list)
                p.SoldCount = sold.GetValueOrDefault(p.Id);

            if (vm.SortBy == "popular")
                list = list.OrderByDescending(p => p.SoldCount).ThenBy(p => p.Name).ToList();

            results = list;

            vm.Products = results.ToList();
            vm.CategoryCounts = _db.Categories
            .Select(c => new { c.Name, Count = visible.Count(p => p.CategoryId == c.Id) })
            .ToDictionary(x => x.Name, x => x.Count);
            vm.TotalProducts = visible.Count();
            return View(vm);
        }

        public IActionResult Details(int id)
        {
            Product? product = _db.Products.Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id && !p.IsHidden && !p.IsRemoved);

            if (product == null)
            {
                TempData["Error"] = "Product not found.";
                return RedirectToAction("Index");
            }
            product.SoldCount = _db.OrderItems.Where(i => i.ProductId == id).Sum(i => i.Quantity);
            return View(product);
        }
    }
}