using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BookShopping.Models.DTOs
{
    public class UpdateOrderStatusDto
    {
        public int OrderId { get; set; }
        [Required(ErrorMessage = "Order Status is required")]
        public int OrderStatusId { get; set; }
        public IEnumerable<SelectListItem> OrderStatusList { get; set; }
    }
}
