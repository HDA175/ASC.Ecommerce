using ASC.Model.BaseTypes;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASC.Model.Models
{
    public class CartItem : BaseEntity
    {
        public int ProductId { get; set; }
        public string? UserId { get; set; }      // null nếu chưa đăng nhập
        public string? SessionId { get; set; }   // dùng cho guest
        public int Quantity { get; set; } = 1;

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}