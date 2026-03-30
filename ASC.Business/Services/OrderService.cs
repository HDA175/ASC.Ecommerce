using ASC.Business.Interfaces;
using ASC.DataAccess.Interfaces;
using ASC.Model.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ASC.Business.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Order> CreateOrderAsync(string userId, List<CartItem> cart, string shippingAddress, string phoneNumber, string email, string paymentMethod)
        {
            var subTotal = cart.Sum(i => (i.Product?.DiscountPrice ?? i.Product?.Price ?? 0) * i.Quantity);
            var shippingFee = 30000m;
            var tax = 0m;
            var totalAmount = subTotal + shippingFee + tax;

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                OrderNumber = GenerateOrderNumber(),
                SubTotal = subTotal,
                ShippingFee = shippingFee,
                Tax = tax,
                TotalAmount = totalAmount,
                PaymentMethod = paymentMethod,
                PaymentStatus = "Pending",
                OrderStatus = "New",
                ShippingAddress = shippingAddress,
                PhoneNumber = phoneNumber,
                Email = email
            };

            await _unitOfWork.Repository<Order>().AddAsync(order);
            await _unitOfWork.CommitAsync();

            foreach (var item in cart)
            {
                var product = item.Product ?? await _unitOfWork.Repository<Product>().GetByIdAsync(item.ProductId);
                var unitPrice = product?.DiscountPrice ?? product?.Price ?? 0;
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = unitPrice,
                    TotalPrice = unitPrice * item.Quantity
                };
                await _unitOfWork.Repository<OrderItem>().AddAsync(orderItem);
            }

            await _unitOfWork.CommitAsync();
            return order;
        }

        public async Task<Order> GetOrderByIdAsync(int id)
            => await _unitOfWork.Repository<Order>().GetByIdAsync(id);

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(string userId)
            => await _unitOfWork.Repository<Order>().FindAsync(
                o => o.UserId == userId,
                q => q.OrderByDescending(o => o.OrderDate));

        public async Task<IEnumerable<OrderItem>> GetOrderItemsByOrderIdAsync(int orderId)
            => await _unitOfWork.Repository<OrderItem>().FindAsync(oi => oi.OrderId == orderId);

        private static string GenerateOrderNumber()
        {
            return "ORD" + DateTime.UtcNow.ToString("yyyyMMddHHmmss") + new Random().Next(1000, 9999);
        }
    }
}