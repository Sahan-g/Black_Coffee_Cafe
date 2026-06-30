using Black_Coffee_Cafe.Data;
using Black_Coffee_Cafe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.SqlClient;

namespace Black_Coffee_Cafe.Controllers
{
    public class OrderController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        private readonly ApplicationDbContext _context;

        public OrderController(IConfiguration configuration, UserManager<User> userManager, ApplicationDbContext context)
        {
            _configuration = configuration;
            _userManager = userManager;
            _context = context;
        }

        [Authorize(Roles = "User")]
        public async Task<IActionResult> Index()
        {
            var userOrders = await GetOrdersAsync(_userManager.GetUserId(User));
            return View(userOrders);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminOrder()
        {
            var userOrders = await GetOrdersAsync();
            userOrders = userOrders.OrderByDescending(o => o.OrderStatus != "Pending").ThenByDescending(o => o.OrderDate).ToList();

            var viewModel = new AdminOrderVM
            {
                Orders = userOrders,
                StatusOptions = GetOrderStatusOptions(),
                StatusUpdateModel = new OrderStatusUpdateModel(),
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(OrderStatusUpdateModel statusUpdateModel)
        {
            if (ModelState.IsValid)
            {
                using (SqlConnection connection = new SqlConnection(_configuration.GetConnectionString("defaultConnection")))
                {
                    await connection.OpenAsync();

                    string updateQuery = "UPDATE Orders SET OrderStatus = @NewStatus WHERE OrderId = @OrderId";

                    using var command = new SqlCommand(updateQuery, connection);
                    command.Parameters.AddWithValue("@NewStatus", statusUpdateModel.NewStatus);
                    command.Parameters.AddWithValue("@OrderId", statusUpdateModel.OrderId);

                    await command.ExecuteNonQueryAsync();
                }

                return RedirectToAction("AdminOrder");
            }

            TempData["ErrorMessage"] = "Error updating order status.";
            return RedirectToAction("AdminOrder");
        }

        private List<SelectListItem> GetOrderStatusOptions()
        {
            return new List<SelectListItem>
            {
                new SelectListItem { Value = "Pending", Text = "Pending" },
                new SelectListItem { Value = "Processing", Text = "Processing" },
                new SelectListItem { Value = "Ready", Text = "Ready" },
                new SelectListItem { Value = "Finished", Text = "Finished" }
            };
        }

        private async Task<List<OrderItem>> GetOrdersAsync(string? userId = null)
        {
            var orders = new List<OrderItem>();

            await using var connection = new SqlConnection(_configuration.GetConnectionString("defaultConnection"));
            await connection.OpenAsync();

            string selectQuery = userId == null
                ? @"SELECT OrderId, cartId, Total, UserId, PaymentMethod, OrderStatus, OrderDate, OrderTime FROM Orders"
                : @"SELECT OrderId, cartId, Total, UserId, PaymentMethod, OrderStatus, OrderDate, OrderTime FROM Orders WHERE UserId = @UserId";

            using (var command = new SqlCommand(selectQuery, connection))
            {
                if (userId != null)
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                }

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    orders.Add(MapOrder(reader));
                }
            }

            foreach (var order in orders)
            {
                order.CartItems = await GetCartItemsByOrderIdAsync(connection, order.OrderId);
            }

            return orders;
        }

        private async Task<List<CartItem>> GetCartItemsByOrderIdAsync(SqlConnection connection, string orderId)
        {
            const string selectCartItemsQuery = @"
            SELECT Id, CartId, MenuItemId, SubTotal, Quantity, Notes, Flavor, Topping, CookingMethod, OrderId
            FROM CartItems
            WHERE OrderId = @OrderId";

            var cartItems = new List<CartItem>();

            using var cartItemsCommand = new SqlCommand(selectCartItemsQuery, connection);
            cartItemsCommand.Parameters.AddWithValue("@OrderId", orderId);

            using var cartItemsReader = await cartItemsCommand.ExecuteReaderAsync();
            while (await cartItemsReader.ReadAsync())
            {
                var cartItem = MapCartItem(cartItemsReader);
                cartItem.MenuItemcart = await _context.MenuItems.FindAsync(cartItem.MenuItemId);
                cartItems.Add(cartItem);
            }

            return cartItems;
        }

        private static OrderItem MapOrder(SqlDataReader reader)
        {
            return new OrderItem
            {
                OrderId = reader.GetString(reader.GetOrdinal("OrderId")),
                cartId = reader.GetInt32(reader.GetOrdinal("cartId")),
                Total = reader.GetDouble(reader.GetOrdinal("Total")),
                User_Id = reader.GetString(reader.GetOrdinal("UserId")),
                PaymentMethod = reader.GetString(reader.GetOrdinal("PaymentMethod")),
                OrderStatus = reader.GetString(reader.GetOrdinal("OrderStatus")),
                OrderDate = reader.GetString(reader.GetOrdinal("OrderDate")),
                OrderTime = reader.GetString(reader.GetOrdinal("OrderTime")),
            };
        }

        private static CartItem MapCartItem(SqlDataReader reader)
        {
            return new CartItem
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                CartId = reader.GetInt32(reader.GetOrdinal("CartId")),
                MenuItemId = reader.GetInt32(reader.GetOrdinal("MenuItemId")),
                SubTotal = reader.GetDouble(reader.GetOrdinal("SubTotal")),
                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                Flavor = reader.GetString(reader.GetOrdinal("Flavor")),
                Topping = reader.GetString(reader.GetOrdinal("Topping")),
                CookingMethod = reader.GetString(reader.GetOrdinal("CookingMethod")),
                OrderId = reader.GetString(reader.GetOrdinal("OrderId")),
            };
        }
    }
}
