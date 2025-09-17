using System.ComponentModel.DataAnnotations;

namespace shopping_cart_RodrigoMoran406158.Domain
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }
}