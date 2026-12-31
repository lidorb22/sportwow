using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class CartService
    {
        private readonly AppDbContext _db;
        private readonly IHttpContextAccessor _http;

        public CartService(AppDbContext db, IHttpContextAccessor http)
        {
            _db = db;
            _http = http;
        }

        private ISession Session => _http.HttpContext!.Session;

        // null = אורח
        private int? UserId
        {
            get
            {
                var user = _http.HttpContext!.User;
                return user.IsInRole("Customer")
                    ? int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!) : null;
            }
        }

        // עגלת אורח: מזהה מוצר -> כמות
        private Dictionary<int, int> ReadGuest()
        {
            string? json = Session.GetString("cart");
            return json == null ? new() : JsonSerializer.Deserialize<Dictionary<int, int>>(json)!;
        }

        public List<CartItem> GetItems()
        {
            if (UserId is int userId)
                return _db.CartItems.Include(c => c.Product).Where(c => c.UserId == userId).ToList();

            var guest = ReadGuest();
            var products = _db.Products.Where(p => guest.Keys.Contains(p.Id)).ToList();
            return products.Select(p => new CartItem
            { ProductId = p.Id, Product = p, Quantity = guest[p.Id] }).ToList();
        }

        public int GetQuantity(int productId) =>
            GetItems().FirstOrDefault(i => i.ProductId == productId)?.Quantity ?? 0;

        // כמות 0 = הסרה
        public void SetQuantity(int productId, int quantity)
        {
            if (UserId is int userId)
            {
                var item = _db.CartItems.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);
                if (quantity <= 0)
                {
                    if (item != null) _db.CartItems.Remove(item);
                }
                else if (item == null)
                    _db.CartItems.Add(new CartItem { UserId = userId, ProductId = productId, Quantity = quantity });
                else
                    item.Quantity = quantity;
                _db.SaveChanges();
            }
            else
            {
                var guest = ReadGuest();
                if (quantity <= 0) guest.Remove(productId);
                else guest[productId] = quantity;
                Session.SetString("cart", JsonSerializer.Serialize(guest));
            }
        }

        // נקרא בהתחברות: מעביר את עגלת האורח למסד
        public void MergeGuestCart(int userId)
        {
            foreach (var (productId, quantity) in ReadGuest())
            {
                var product = _db.Products.Find(productId);
                if (product == null || product.Stock == 0) continue;

                var item = _db.CartItems.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);
                if (item == null)
                {
                    item = new CartItem { UserId = userId, ProductId = productId };
                    _db.CartItems.Add(item);
                }
                item.Quantity = Math.Min(item.Quantity + quantity, product.Stock);
            }
            _db.SaveChanges();
            Session.Remove("cart");
        }
    }
}