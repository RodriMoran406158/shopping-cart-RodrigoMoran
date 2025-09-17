using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace shopping_cart_RodrigoMoran406158.Domain
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }
        public User User { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
