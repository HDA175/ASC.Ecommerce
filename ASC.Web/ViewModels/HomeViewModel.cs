using ASC.Model.Models;
using System.Collections.Generic;

namespace ASC.Web.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<VoucherViewModel> Vouchers { get; set; }
        public IEnumerable<Product> NewProductsForMen { get; set; }
        public IEnumerable<Product> NewProductsForWomen { get; set; }
        public IEnumerable<Product> NewProductsForBoys { get; set; }
        public IEnumerable<Product> NewProductsForGirls { get; set; }
        public IEnumerable<Product> AllNewProducts { get; set; }
    }

    public class VoucherViewModel
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string ExpiryText { get; set; }
    }
}