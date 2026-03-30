using ASC.Business.Interfaces;
using ASC.Model.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace ASC.Web.Controllers
{
    public class CartController : BaseController
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartController(IProductService productService, ICartService cartService, IHttpContextAccessor httpContextAccessor)
        {
            _productService = productService;
            _cartService = cartService;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetUserId() => User.Identity?.IsAuthenticated == true ? User.Identity.Name : null;
        private string GetSessionId() => _httpContextAccessor.HttpContext.Session.Id;

        public async Task<IActionResult> Index()
        {
            var cart = await _cartService.GetCartItemsAsync(GetUserId(), GetSessionId());
            foreach (var item in cart)
            {
                if (item.Product == null)
                    item.Product = await _productService.GetProductByIdAsync(item.ProductId);
            }
            var total = cart.Sum(i => (i.Product?.DiscountPrice ?? i.Product?.Price ?? 0) * i.Quantity);
            ViewBag.Total = total;
            return View(cart);
        }

        public async Task<IActionResult> Add(int id, int quantity = 1)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null || !product.IsPublished || product.IsDeleted)
            {
                TempData["Error"] = "Sản phẩm không tồn tại.";
                return RedirectToAction("Index", "Product");
            }

            var cart = await _cartService.GetCartItemsAsync(GetUserId(), GetSessionId());
            var existing = cart.FirstOrDefault(c => c.ProductId == id);
            if (existing != null)
                existing.Quantity += quantity;
            else
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Product = product,
                    Quantity = quantity,
                    SessionId = GetSessionId(),
                    UserId = GetUserId()
                });

            await _cartService.SaveCartAsync(GetUserId(), GetSessionId(), cart);
            TempData["Success"] = "Đã thêm vào giỏ hàng.";
            return RedirectToAction("Index", "Product");
        }

        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            if (quantity <= 0) return RedirectToAction("Index");
            var cart = await _cartService.GetCartItemsAsync(GetUserId(), GetSessionId());
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                item.Quantity = quantity;
                await _cartService.SaveCartAsync(GetUserId(), GetSessionId(), cart);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Remove(int productId)
        {
            var cart = await _cartService.GetCartItemsAsync(GetUserId(), GetSessionId());
            var item = cart.FirstOrDefault(c => c.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
                await _cartService.SaveCartAsync(GetUserId(), GetSessionId(), cart);
            }
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearCartAsync(GetUserId(), GetSessionId());
            return RedirectToAction("Index");
        }
    }
}