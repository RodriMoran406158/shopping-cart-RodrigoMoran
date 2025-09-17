using shopping_cart_RodrigoMoran406158.Domain;

namespace shopping_cart_RodrigoMoran406158.Services.Users
{
    public interface IUserProfileService
    {
        Task<User> GetUserAsync();
    }
}
