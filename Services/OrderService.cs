using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Services
{
    public class OrderService
    {
        private readonly AppDbContext _db;
        public OrderService(AppDbContext db) { _db = db; }

        public Order? Find(int userId, Guid checkoutId) =>
            _db.Orders.FirstOrDefault(o => o.UserId == userId && o.CheckoutId == checkoutId);

        // מחזיר null אם אי אפשר להשלים את ההזמנה
        public Order? Place(int userId, CheckoutViewModel vm, List<CartItem> items)
        {
            using var transaction = _db.Database.BeginTransaction();
            try
            {
                foreach (var item in items)
                {
                    int id = item.ProductId, quantity = item.Quantity;

                    // מוריד מלאי רק אם עדיין יש מספיק, בפקודה אחת במסד
                    int updated = _db.Products
                        .Where(p => p.Id == id && !p.IsHidden && !p.IsRemoved && p.Stock >= quantity)
                        .ExecuteUpdate(s => s.SetProperty(p => p.Stock, p => p.Stock - quantity));

                    if (updated == 0)
                    {
                        transaction.Rollback();
                        return Find(userId, vm.CheckoutId);
                    }
                }

                var order = new Order
                {
                    UserId = userId,
                    CheckoutId = vm.CheckoutId,
                    FirstName = vm.FirstName,
                    LastName = vm.LastName,
                    Street = vm.Street,
                    City = vm.City,
                    State = vm.State,
                    ZipCode = vm.ZipCode,
                    Items = items.Select(i => new OrderItem
                    {
                        ProductId = i.ProductId,
                        ProductName = i.Product!.Name,
                        ImageUrl = i.Product.ImageUrl,
                        Quantity = i.Quantity,
                        UnitPrice = Math.Round(i.Product.CurrentPrice, 2)
                    }).ToList()
                };
                order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);
                _db.Orders.Add(order);
                _db.SaveChanges();

                if (vm.ProductId == null)   // Buy Now לא נוגע בעגלה
                {
                    var ids = items.Select(i => i.ProductId).ToList();
                    _db.CartItems.Where(c => c.UserId == userId && ids.Contains(c.ProductId)).ExecuteDelete();
                }

                transaction.Commit();
                return order;
            }
            catch (DbUpdateException)   // למשל אותו CheckoutId פעמיים
            {
                transaction.Rollback();
                _db.ChangeTracker.Clear();
                return Find(userId, vm.CheckoutId);
            }
        }
    }
}