using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public bool IsHidden { get; set; }
        public bool IsRemoved { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 100000, ErrorMessage = "Price must be above 0.")]
        public decimal Price { get; set; }

        [Range(0, 10000, ErrorMessage = "Stock cannot be negative.")]
        public int Stock { get; set; }

        [Required, Url]
        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        public string Specifications { get; set; } = string.Empty;
        public int? DiscountPercent { get; set; }
        public DateOnly? DiscountStart { get; set; }
        public DateOnly? DiscountEnd { get; set; }

        // מאפיינים מחושבים (בלי set), לא נשמרים במסד
        public bool IsOnSale
        {
            get
            {
                DateOnly today = DateOnly.FromDateTime(DateTime.Today);
                return DiscountPercent != null && DiscountStart <= today && today <= DiscountEnd;
            }
        }

        public decimal CurrentPrice =>
            IsOnSale ? Math.Round(Price * (100 - DiscountPercent!.Value) / 100, 2) : Price;
        [NotMapped]   // לא נשמר במסד, מחושב מההזמנות
        public int SoldCount { get; set; }
    }
}