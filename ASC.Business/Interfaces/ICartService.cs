using ASC.Model.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ASC.Business.Interfaces
{
    public interface ICartService
    {
        Task<List<CartItem>> GetCartItemsAsync(string userId, string sessionId);
        Task SaveCartAsync(string userId, string sessionId, List<CartItem> cart);
        Task ClearCartAsync(string userId, string sessionId);
    }
}