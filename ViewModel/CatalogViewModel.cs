using WebApplication1.Models;

namespace WebApplication1.ViewModel
{
    public class CatalogViewModel
    {
        // מה שהמשתמש בחר. ה-? אומר שמותר להשאיר ריק
        public string? Search { get; set; }
        public string? Category { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool InStockOnly { get; set; }
        public string? SortBy { get; set; }

        // מה שהשרת מחזיר
        public List<Product> Products { get; set; } = new();
        public Dictionary<string, int> CategoryCounts { get; set; } = new();
        public int TotalProducts { get; set; }
        public string? ErrorMessage { get; set; }
        public bool OnSaleOnly { get; set; }
    }
}