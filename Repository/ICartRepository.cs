namespace BookShopping
{
    public interface ICartRepository
    {
        public Task<int> AddItem(int bookId, int qty);
        public Task<int> RemoveItem(int bookId);
        public Task<ShoppingCart> getCart(string userId);
        public Task<ShoppingCart> GetUserCart();
        public Task<bool> DoCheck(CheckoutModel model);
        Task<int> GetCartItemCount(string userId = "");


    }
}