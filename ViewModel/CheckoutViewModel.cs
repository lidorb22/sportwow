using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using WebApplication1.Models;

namespace WebApplication1.ViewModel
{
    public class CheckoutViewModel
    {
        public Guid CheckoutId { get; set; }
        public int? ProductId { get; set; }      // רק ב-Buy Now
        public decimal ShownTotal { get; set; }  // הסכום שהלקוח ראה

        [Required, StringLength(50)] public string FirstName { get; set; } = "";
        [Required, StringLength(50)] public string LastName { get; set; } = "";
        [Required, StringLength(100)] public string Street { get; set; } = "";
        [Required, StringLength(50)] public string City { get; set; } = "";
        [Required, StringLength(50)] public string State { get; set; } = "";

        [Required, RegularExpression(@"^\d{5,7}$", ErrorMessage = "ZIP code must be 5-7 digits.")]
        public string ZipCode { get; set; } = "";

        [Required, RegularExpression("^(success|failure)$", ErrorMessage = "Choose a payment result.")]
        public string PaymentResult { get; set; } = "success";

        [ValidateNever] public List<CartItem> Items { get; set; } = new();
    }
}