using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using shopping_cart_RodrigoMoran406158.Context;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace shopping_cart_RodrigoMoran406158.Services.Auth
{
    public class LoginService :IloginService
    {
        private readonly ShoppingCartContext _context;
        public LoginService(ShoppingCartContext context)
        {
            _context = context;
        }
        public async Task<string> ValidateUserAsync(string username, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x =>
                        x.UserName == username &&
                        x.Password == password);
            if (user == null)
            {
                return null;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role,user.Role)
            };

            var tokenDescription = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(120),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes("ashdsahdjksakjsdkjbvkjnlxbdnjlkbvkjxlbkxjnkjxbvcb")
                        ),
                    SecurityAlgorithms.HmacSha256Signature)
                );

            var token = new JwtSecurityTokenHandler().WriteToken(tokenDescription);

            return token;
        }
    }
}
