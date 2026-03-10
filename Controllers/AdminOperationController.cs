using BookShopping.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookShopping.Controllers
{
    [Authorize(Roles = nameof(Roles.Admin))]
    public class AdminOperationController : Controller
    {
        private readonly IUserOrderRepository _userOrderRepository;

        public AdminOperationController(IUserOrderRepository userOrderRepository)
        {
            _userOrderRepository = userOrderRepository;
        }
        public async Task<IActionResult> AllOrders()
        {
            var orders = await _userOrderRepository.UserOrders(true);
            return View(orders);
        }
        public async Task<IActionResult> TogglePaymentStatus(int orderId)
        {
            try
            {
                await _userOrderRepository.TogglePaymentStatus(orderId);

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            return RedirectToAction(nameof(AllOrders));

        }
        [HttpGet]
        public async Task<IActionResult> UpdateOrderStatus(int orderId)
        {
            var order = await _userOrderRepository.GetOrderById(orderId);
            if (order == null)
            {
                throw new InvalidOperationException($"Order with ID {orderId} not found.");
            }
            var orderStatusList = (await _userOrderRepository.GetOrderStatuses())
                                 .Select(orderStatus =>
                                 {
                                     return new SelectListItem
                                     {
                                         Value = orderStatus.Id.ToString(),
                                         Text = orderStatus.StatusName,
                                         Selected = orderStatus.Id == order.OrderStatusId
                                     };
                                 });
            var data = new UpdateOrderStatusDto
            {
                OrderId = orderId,
                OrderStatusId = order.OrderStatusId,
                OrderStatusList = orderStatusList
            };

            return View(data);

        }
        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(UpdateOrderStatusDto data)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"ModelState Error: {error.ErrorMessage}");
                }

                data.OrderStatusList = (await _userOrderRepository.GetOrderStatuses()).Select(orderStatus =>
                {
                    return new SelectListItem { Value = orderStatus.Id.ToString(), Text = orderStatus.StatusName, Selected = orderStatus.Id == data.OrderStatusId };
                });

                return View(data);
            }

            try
            {
                Console.WriteLine($"Attempting to update Order {data.OrderId} with Status {data.OrderStatusId}");
                await _userOrderRepository.ChangeOrderStatus(data);
                Console.WriteLine($"Successfully updated Order {data.OrderId}");
                TempData["msg"] = "Order status updated successfully";
                return RedirectToAction(nameof(AllOrders));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating order: {ex.Message}");
                TempData["msg"] = $"Error: {ex.Message}";
                data.OrderStatusList = (await _userOrderRepository.GetOrderStatuses()).Select(orderStatus =>
                {
                    return new SelectListItem { Value = orderStatus.Id.ToString(), Text = orderStatus.StatusName, Selected = orderStatus.Id == data.OrderStatusId };
                });
                return View(data);
            }
        }
    }
}
