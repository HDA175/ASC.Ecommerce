using ASC.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ASC.Web.Controllers
{
    [Authorize]
    public class OrderController : BaseController
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IProductService _productService;

        public OrderController(IOrderService orderService, ICartService cartService, IProductService productService)
        {
            _orderService = orderService;
            _cartService = cartService;
            _productService = productService;
        }

        private string GetUserId() => User.Identity.Name;

        public async Task<IActionResult> Checkout()
        {
            var cart = await _cartService.GetCartItemsAsync(GetUserId(), null);
            if (cart == null || cart.Count == 0)
                return RedirectToAction("Index", "Cart");

            foreach (var item in cart)
            {
                if (item.Product == null)
                    item.Product = await _productService.GetProductByIdAsync(item.ProductId);
            }

            var total = cart.Sum(i => (i.Product?.DiscountPrice ?? i.Product?.Price ?? 0) * i.Quantity);
            ViewBag.Total = total;
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(string shippingAddress, string phoneNumber, string email, string paymentMethod)
        {
            var cart = await _cartService.GetCartItemsAsync(GetUserId(), null);
            if (cart == null || cart.Count == 0)
            {
                ModelState.AddModelError("", "Giỏ hàng trống.");
                return View("Checkout", cart);
            }

            foreach (var item in cart)
            {
                if (item.Product == null)
                    item.Product = await _productService.GetProductByIdAsync(item.ProductId);
            }

            var order = await _orderService.CreateOrderAsync(GetUserId(), cart, shippingAddress, phoneNumber, email, paymentMethod);
            await _cartService.ClearCartAsync(GetUserId(), null);

            return RedirectToAction("OrderConfirmation", new { id = order.Id });
        }

        public async Task<IActionResult> OrderConfirmation(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null || order.UserId != GetUserId())
                return NotFound();

            var orderItems = await _orderService.GetOrderItemsByOrderIdAsync(id);
            ViewBag.OrderItems = orderItems;
            return View(order);
        }

        public async Task<IActionResult> MyOrders()
        {
            var orders = await _orderService.GetOrdersByUserIdAsync(GetUserId());
            return View(orders);
        }
    }
}