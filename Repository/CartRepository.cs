using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.EntityFrameworkCore;

namespace BookShopping.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<IdentityUser> _userManager;
        public CartRepository(ApplicationDbContext db,IHttpContextAccessor httpContextAccessor,
            UserManager<IdentityUser> userManager)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
        }
        public async Task<int> AddItem(int bookId, int qty)
        {
            string userId = GetUserId();
            await using var transaction =await _db.Database.BeginTransactionAsync();
            try
            {
                if (string.IsNullOrEmpty(userId))
                    throw new Exception ("User not logged in");

                var cart = await getCart(userId);

                if (cart is null)
                {
                    cart = new ShoppingCart
                    {
                        UserId = userId
                    };
                    _db.ShoppingCarts.Add(cart);
                }
                await _db.SaveChangesAsync();
                //cart details
                var cartItem =await _db.CartDetails.FirstOrDefaultAsync(a => a.ShoppingCartId == cart.Id && a.BookId == bookId);
                if(cartItem is not null)
                {
                    cartItem.Quantity += qty;
                }
                else
                {
                    var book = _db.Books.Find(bookId);
                    cartItem = new CartDetail
                    {
                        BookId = bookId,
                        ShoppingCartId = cart.Id,
                        Quantity = qty,
                        UnitPrice = book.Price
                    };
                    _db.CartDetails.Add(cartItem);
                }
                await _db.SaveChangesAsync();
                transaction.Commit();
               
            }
            catch (Exception ex)
            {
                
            }
            var cartItemCount =await GetCartItemCount(userId);
            return cartItemCount;

        }
        public async Task<int> RemoveItem(int bookId)
        {
            string userId = GetUserId();
            try
            {
                if (string.IsNullOrEmpty(userId))
                    throw new Exception("User not logged in");

                var cart = await getCart(userId);

                if (cart is null)
                {
                    throw new Exception("Invalid Cart");

                }
                //cart details
                var cartItem = await _db.CartDetails.FirstOrDefaultAsync(a => a.ShoppingCartId == cart.Id && a.BookId == bookId);
                if (cartItem is null) 
                    throw new Exception("No items in cart");

                else if (cartItem.Quantity ==1){
                   _db.CartDetails.Remove(cartItem);
                }
                else
                {
                    cartItem.Quantity -= 1;
                }
                await _db.SaveChangesAsync();
                
            }
            catch (Exception ex)
            {
               
            }
            var cartItemCount = await GetCartItemCount(userId);
            return cartItemCount;

        }
        public async Task<ShoppingCart> GetUserCart()
        {
            var userId = GetUserId();
            if(userId is null)
            {
                throw new Exception("Invalid user id");
            }
            var shoppingCart = await _db.ShoppingCarts
                                .Include(a => a.CartDetails)
                                .ThenInclude(a => a.Book)
                                .ThenInclude(a => a.Genre)
                                .Where(a => a.UserId == userId).FirstOrDefaultAsync();
            return shoppingCart;

        }
        public async Task<ShoppingCart> getCart(string userId)
        {
            var cart =await _db.ShoppingCarts.FirstOrDefaultAsync(x => x.UserId == userId);
            return cart;
        }
        public async Task<int> GetCartItemCount(string userId = "")
        {
            if (string.IsNullOrEmpty(userId))
            {
                userId = GetUserId();
            }
            var data = await (from cart in _db.ShoppingCarts
                              join cartDetail in _db.CartDetails
                              on cart.Id equals cartDetail.ShoppingCartId
                              where cart.UserId == userId
                              select new
                              {
                                  cartDetail.Id
                              }).ToListAsync();
            return data.Count;
        }
        public async Task<bool> DoCheck(CheckoutModel model)
        {
            await using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                // move data from cartDetail to order and order detail then we will remove cart detail 
                // entry->order, orderdetail
                // remove data-> cartDetail
                var userId = GetUserId();
                if (string.IsNullOrEmpty(userId))
                    throw new UnauthorizedAccessException("User is not logged-in");

                var cart = await getCart(userId);
                if (cart is null)
                    throw new InvalidOperationException("Invalid cart");

                var cartDetails = _db.CartDetails
                    .Where(a => a.ShoppingCartId == cart.Id).ToList();
                if(cartDetails.Count ==0)
                    throw new InvalidOperationException("Cart is empty");

                var pendingRecord = _db.OrderStatuses.FirstOrDefault(s=>s.StatusName== "Pending");
                if(pendingRecord is null)
                    throw new InvalidOperationException("Order status does not have Pending status");

                var order = new Order
                {
                    UserId = userId,
                    CreateDate = DateTime.UtcNow,
                    Name = model.Name,
                    Email = model.Email,
                    MobileNumber = model.MobileNumber,
                    Address = model.Address,
                    PaymentMethod= model.PaymentMethod,
                    IsPaid = false,
                    OrderStatusId = pendingRecord.Id,
                };
                _db.Orders.Add(order);
                await _db.SaveChangesAsync();
                foreach(var item in cartDetails)
                {
                    var orderDetail = new OrderDetails
                    {
                        BookId = item.BookId,
                        OrderId = order.Id,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,

                    };
                    _db.OrderDetails.Add(orderDetail);

                    // update stock here

                    //var stock = await _db.Stocks.FirstOrDefaultAsync(a => a.BookId == item.BookId);
                    //if (stock == null)
                    //{
                    //    throw new InvalidOperationException("Stock is null");
                    //}

                    //if (item.Quantity > stock.Quantity)
                    //{
                    //    throw new InvalidOperationException($"Only {stock.Quantity} items(s) are available in the stock");
                    //}
                    //// decrease the number of quantity from the stock table
                    //stock.Quantity -= item.Quantity;

                }

                _db.CartDetails.RemoveRange(cartDetails);
                await _db.SaveChangesAsync();
                transaction.Commit();
                return true;

            }
            catch (Exception ex)
            {
                throw;
            }

        }

        private string GetUserId()
        {
            var principle = _httpContextAccessor.HttpContext.User;
            string userId = _userManager.GetUserId(principle);
            return userId;
        }
    }
}
