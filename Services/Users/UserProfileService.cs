using Microsoft.EntityFrameworkCore;
using shopping_cart_RodrigoMoran406158.Context;
using shopping_cart_RodrigoMoran406158.Domain;
using System.Security.Claims;

namespace shopping_cart_RodrigoMoran406158.Services.Users
{
    public class UserProfileService : IUserProfileService
    {
        private readonly ShoppingCartContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UserProfileService(ShoppingCartContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<User> GetUserAsync()
        {
            if (_httpContextAccessor.HttpContext == null)
            {
                return null;
            }

            var userIdClaim = _httpContextAccessor.HttpContext.User.Claims
                .FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return null;
            }

            var userId = Guid.Parse(userIdClaim.Value);
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);

            return user;
        }
    }
}
