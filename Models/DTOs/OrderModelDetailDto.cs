namespace BookShopping.Models.DTOs
{
    public class OrderModelDetailDto
    {
        public string DivId { get; set; }

        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public bool IsPaid { get; set; }
        public double TotalAmount { get; set; }

        public IEnumerable<OrderDetails> OrderDetails { get; set; }
    }
}
