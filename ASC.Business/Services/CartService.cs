using ASC.Business.Interfaces;
using ASC.DataAccess.Interfaces;
using ASC.Model.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ASC.Business.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<CartItem>> GetCartItemsAsync(string userId, string sessionId)
        {
            if (!string.IsNullOrEmpty(userId))
                return (await _unitOfWork.Repository<CartItem>().FindAsync(c => c.UserId == userId)).ToList();
            if (!string.IsNullOrEmpty(sessionId))
                return (await _unitOfWork.Repository<CartItem>().FindAsync(c => c.SessionId == sessionId)).ToList();
            return new List<CartItem>();
        }

        public async Task SaveCartAsync(string userId, string sessionId, List<CartItem> cart)
        {
            // Xóa giỏ hàng cũ
            if (!string.IsNullOrEmpty(userId))
            {
                var existing = await _unitOfWork.Repository<CartItem>().FindAsync(c => c.UserId == userId);
                _unitOfWork.Repository<CartItem>().RemoveRange(existing);
                foreach (var item in cart)
                {
                    item.UserId = userId;
                    item.SessionId = null;
                    await _unitOfWork.Repository<CartItem>().AddAsync(item);
                }
            }
            else if (!string.IsNullOrEmpty(sessionId))
            {
                var existing = await _unitOfWork.Repository<CartItem>().FindAsync(c => c.SessionId == sessionId);
                _unitOfWork.Repository<CartItem>().RemoveRange(existing);
                foreach (var item in cart)
                {
                    item.SessionId = sessionId;
                    item.UserId = null;
                    await _unitOfWork.Repository<CartItem>().AddAsync(item);
                }
            }
            await _unitOfWork.CommitAsync();
        }

        public async Task ClearCartAsync(string userId, string sessionId)
        {
            if (!string.IsNullOrEmpty(userId))
            {
                var items = await _unitOfWork.Repository<CartItem>().FindAsync(c => c.UserId == userId);
                _unitOfWork.Repository<CartItem>().RemoveRange(items);
            }
            else if (!string.IsNullOrEmpty(sessionId))
            {
                var items = await _unitOfWork.Repository<CartItem>().FindAsync(c => c.SessionId == sessionId);
                _unitOfWork.Repository<CartItem>().RemoveRange(items);
            }
            await _unitOfWork.CommitAsync();
        }
    }
}