using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    public record AiRequest(string? Message);

    public class AiController : Controller
    {
        private readonly AppDbContext _db;
        private readonly GeminiService _gemini;
        private readonly ILogger<AiController> _logger;

        public AiController(AppDbContext db, GeminiService gemini, ILogger<AiController> logger)
        { _db = db; _gemini = gemini; _logger = logger; }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Ask([FromBody] AiRequest request)
        {
            string question = request?.Message?.Trim() ?? "";
            if (question.Length == 0 || question.Length > 500)
                return BadRequest(new { message = "Write a question of up to 500 characters." });

            // ה-AI רואה רק מוצרים שמופיעים בחנות
            var catalog = _db.Products.Include(p => p.Category)
                .Where(p => !p.IsHidden && !p.IsRemoved).ToList();

            AiResult ai;
            try { ai = await _gemini.AskAsync(question, catalog); }
            catch (Exception ex)   // כישלון, timeout, מכסה או תשובה לא תקינה
            {
                _logger.LogError(ex, "AI request failed");
                return StatusCode(503, new { message = "The assistant is unavailable right now. Please try again." });
            }

            // אימות: רק מזהים שקיימים בקטלוג
            var returned = ai.Products ?? new();
            var picks = returned.DistinctBy(x => x.Id)
                .Select(x => (Product: catalog.FirstOrDefault(p => p.Id == x.Id), x.Reason))
                .Where(x => x.Product != null).ToList();

            string message = ai.Message;
            object? comparison = null;

            if (ai.Intent == "recommend")
            {
                picks = picks.Where(x => x.Product!.Stock > 0).Take(3).ToList();
                if (picks.Count == 0) message = "No exact match found. Try broadening your category or budget.";
            }
            else if (ai.Intent == "compare")
            {
                picks = picks.Take(2).ToList();
                if (picks.Count < 2) message = "I couldn't find two products to compare. Please use their exact names.";
                else comparison = Compare(picks[0].Product!, picks[1].Product!);
            }
            else
            {
                picks = picks.Take(3).ToList();
                if (returned.Count > 0 && picks.Count == 0) message = "I couldn't find that product in our catalog.";
            }

            return Json(new
            {
                message,
                comparison,
                products = picks.Select(x => new   // כל הנתונים מהמסד
                {
                    name = x.Product!.Name,
                    price = $"${x.Product.CurrentPrice:0.00}",
                    stock = x.Product.Stock,
                    image = x.Product.ImageUrl,
                    url = Url.Action("Details", "Products", new { id = x.Product.Id }),
                    reason = x.Reason
                })
            });
        }

        // טבלת ההשוואה נבנית בשרת, ולא על ידי ה-AI
        private static object Compare(Product a, Product b)
        {
            var first = Specs(a);
            var second = Specs(b);
            var rows = new List<object>
            {
                new { label = "Price", first = $"${a.CurrentPrice:0.00}", second = $"${b.CurrentPrice:0.00}" },
                new { label = "Stock", first = a.Stock.ToString(), second = b.Stock.ToString() },
                new { label = "Category", first = a.Category!.Name, second = b.Category!.Name }
            };
            foreach (var key in first.Keys.Union(second.Keys, StringComparer.OrdinalIgnoreCase))
                rows.Add(new
                {
                    label = key,
                    first = first.GetValueOrDefault(key, "Not available"),
                    second = second.GetValueOrDefault(key, "Not available")
                });
            return new { names = new[] { a.Name, b.Name }, rows };
        }

        private static Dictionary<string, string> Specs(Product p)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var line in p.Specifications.Split(new[] { '\n', ';' },
                         StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var parts = line.Split(':', 2, StringSplitOptions.TrimEntries);
                string key = parts.Length == 2 ? parts[0] : "Feature";
                string value = parts[parts.Length - 1];
                result[key] = result.TryGetValue(key, out var old) ? $"{old}, {value}" : value;
            }
            return result;
        }
    }
}