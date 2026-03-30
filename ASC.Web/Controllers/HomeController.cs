using ASC.Business.Interfaces;
using ASC.Web.Models.ViewModels;   // <-- thêm dòng này
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ASC.Web.Controllers
{
    public class HomeController : BaseController
    {
        private readonly IProductService _productService;

        public HomeController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index()
        {
            // Giả sử bạn đã implement các method trong ProductService
            var newProductsForMen = await _productService.GetNewProductsByCategoryAsync("Nam", 8);
            var newProductsForWomen = await _productService.GetNewProductsByCategoryAsync("Nữ", 8);
            var newProductsForBoys = await _productService.GetNewProductsByCategoryAsync("Bé trai", 8);
            var newProductsForGirls = await _productService.GetNewProductsByCategoryAsync("Bé gái", 8);
            var allNewProducts = await _productService.GetNewProductsAsync(12);

            var vouchers = new List<VoucherViewModel>
            {
                new VoucherViewModel { Code = "Voucher50K", Description = "Giảm 50k cho đơn từ 999k", ExpiryText = "Còn 1 ngày" },
                new VoucherViewModel { Code = "Voucher80K", Description = "Giảm 80k cho đơn Online đầu tiên từ 399k", ExpiryText = "Còn 1 ngày" }
            };

            var model = new HomeViewModel
            {
                Vouchers = vouchers,
                NewProductsForMen = newProductsForMen,
                NewProductsForWomen = newProductsForWomen,
                NewProductsForBoys = newProductsForBoys,
                NewProductsForGirls = newProductsForGirls,
                AllNewProducts = allNewProducts
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}