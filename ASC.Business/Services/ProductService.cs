using ASC.Business.Interfaces;
using ASC.DataAccess.Interfaces;
using ASC.Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ASC.Business.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Product>> GetProductsAsync(int? categoryId, string search)
        {
            var products = await _unitOfWork.Repository<Product>().GetAllAsync();
            products = products.Where(p => p.IsPublished && !p.IsDeleted);

            if (categoryId.HasValue)
                products = products.Where(p => p.CategoryId == categoryId.Value);

            if (!string.IsNullOrEmpty(search))
                products = products.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

            return products.OrderByDescending(p => p.CreatedDate).ToList();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _unitOfWork.Repository<Product>().GetByIdAsync(id);
        }

        public async Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count)
        {
            var products = await _unitOfWork.Repository<Product>().GetAllAsync();
            return products.Where(p => p.IsPublished && !p.IsDeleted && p.IsFeatured)
                           .OrderByDescending(p => p.CreatedDate)
                           .Take(count)
                           .ToList();
        }
        public async Task<IEnumerable<Product>> GetNewProductsAsync(int count)
        {
            var products = await _unitOfWork.Repository<Product>().GetAllAsync();
            return products.Where(p => p.IsPublished && !p.IsDeleted)
                           .OrderByDescending(p => p.CreatedDate)
                           .Take(count)
                           .ToList();
        }

        public async Task<IEnumerable<Product>> GetNewProductsByCategoryAsync(string categoryName, int count)
        {
            // Giả sử Category có thuộc tính Name
            var products = await _unitOfWork.Repository<Product>().GetAllAsync();
            return products.Where(p => p.IsPublished && !p.IsDeleted && p.Category != null && p.Category.Name == categoryName)
                           .OrderByDescending(p => p.CreatedDate)
                           .Take(count)
                           .ToList();
        }
    }
}