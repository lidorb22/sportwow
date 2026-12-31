using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers
{
    [Authorize(Roles = "Customer")]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _db;
        public OrdersController(AppDbContext db) { _db = db; }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public IActionResult Index()
        {
            var orders = _db.Orders.Include(o => o.Items)
                .Where(o => o.UserId == CurrentUserId)
                .OrderByDescending(o => o.Id)
                .ToList();
            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var order = _db.Orders
                .Include(o => o.Items).ThenInclude(i => i.Product).ThenInclude(p => p!.Category)
                .FirstOrDefault(o => o.Id == id && o.UserId == CurrentUserId);
            return order == null ? NotFound() : View(order);
        }
    }
}