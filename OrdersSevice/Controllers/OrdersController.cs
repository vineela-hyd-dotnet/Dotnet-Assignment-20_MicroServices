using Microsoft.AspNetCore.Mvc;
using OrdersSevice.Models;
using OrdersSevice.Services;

namespace OrdersSevice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Orders> Orders = new();
        private readonly ProductApiClient _productClient;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(ProductApiClient productClient, ILogger<OrdersController> logger)
        {
            _productClient = productClient;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            _logger.LogInformation("Fetching all orders. Total count: {Count}", Orders.Count);
            return Ok(Orders);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var order = Orders.FirstOrDefault(x => x.OrderId == id);
            if (order == null)
            {
                _logger.LogWarning("Order with Id {OrderId} not found", id);
                return NotFound("Order Id not found");
            }

            _logger.LogInformation("Fetched order {OrderId}", id);
            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(int productId, int quantity)
        {
            _logger.LogInformation("Placing order for ProductId {ProductId} with Quantity {Quantity}", productId, quantity);

            var product = await _productClient.GetProductByIdAsync(productId);
            if (product == null)
            {
                _logger.LogWarning("Product with Id {ProductId} not found", productId);
                return NotFound("Product not found");
            }

            var order = new Orders
            {
                OrderId = new Random().Next(1, 10000),
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = quantity,
                TotalPrice = product.Price * quantity
            };

            Orders.Add(order);

            _logger.LogInformation("Order {OrderId} placed successfully for Product {ProductId}", order.OrderId, productId);

            return CreatedAtAction(nameof(Get), new { id = order.OrderId }, order);
        }
    }
}
