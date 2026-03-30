using System;
using System.Linq;
using System.Threading.Tasks;
using ASC.Model.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ASC.DataAccess
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Đảm bảo database đã tạo
            await context.Database.MigrateAsync();

            // Thêm category nếu chưa có
            if (!context.Categories.Any())
            {
                var categories = new[]
                {
                    new Category { Name = "Áo thun", Description = "Áo thun nam nữ" },
                    new Category { Name = "Quần jean", Description = "Quần jean các loại" },
                    new Category { Name = "Áo sơ mi", Description = "Áo sơ mi công sở" },
                    new Category { Name = "Đầm", Description = "Đầm nữ thời trang" }
                };
                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            // Thêm sản phẩm mẫu
            if (!context.Products.Any())
            {
                var categories = await context.Categories.ToListAsync();
                var products = new[]
                {
                    new Product { Name = "Áo thun cotton", SKU = "AT001", Price = 199000, CategoryId = categories[0].Id, StockQuantity = 100, IsPublished = true, IsFeatured = true, ImageUrl = "/images/ao-thun.jpg" },
                    new Product { Name = "Quần jean rách", SKU = "QJ001", Price = 499000, CategoryId = categories[1].Id, StockQuantity = 50, IsPublished = true, IsFeatured = true, ImageUrl = "/images/quan-jean.jpg" },
                    new Product { Name = "Áo sơ mi trắng", SKU = "AS001", Price = 299000, CategoryId = categories[2].Id, StockQuantity = 80, IsPublished = true, IsFeatured = false, ImageUrl = "/images/ao-so-mi.jpg" },
                    new Product { Name = "Đầm maxi", SKU = "DM001", Price = 599000, CategoryId = categories[3].Id, StockQuantity = 30, IsPublished = true, IsFeatured = true, ImageUrl = "/images/dam-maxi.jpg" }
                };
                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
            }

            // Tạo user admin nếu cần
            string adminEmail = "admin@example.com";
            string adminPassword = "Admin@123";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail };
                await userManager.CreateAsync(admin, adminPassword);
            }
        }
    }
}