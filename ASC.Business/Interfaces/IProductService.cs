// ASC.Business/Interfaces/IProductService.cs
using ASC.Model.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ASC.Business.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync(int? categoryId, string search);
        Task<Product> GetProductByIdAsync(int id);
        Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count); // thêm dòng này
        Task<IEnumerable<Product>> GetNewProductsAsync(int count);
        Task<IEnumerable<Product>> GetNewProductsByCategoryAsync(string categoryName, int count);
    }
}