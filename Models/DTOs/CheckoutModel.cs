using BookShopping.Constants;
using System.ComponentModel.DataAnnotations;

namespace BookShopping.Models.DTOs
{
    public class CheckoutModel
    {
        [Required]
        [MaxLength(30)]
        public string? Name { get; set; }
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
        [Required]
        public string? MobileNumber { get; set; }
        [Required]
        public string? Address { get; set; }
        [Required]
        public PaymentMethods PaymentMethod { get; set; }

    }
}
