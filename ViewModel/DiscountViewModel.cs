using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModel
{
    public class DiscountViewModel
    {
        public int Id { get; set; }

        [Required, Range(1, 90)]
        public int? Percent { get; set; }

        [Required]
        public DateOnly? Start { get; set; }

        [Required]
        public DateOnly? End { get; set; }
    }
}