using shopping_cart_RodrigoMoran406158.Dtos;
using shopping_cart_RodrigoMoran406158.Services.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace shopping_cart_RodrigoMoran406158.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : Controller
    {                
            private readonly IloginService _loginService;
            public LoginController(IloginService loginService)
            {
                _loginService = loginService;
            }

            [HttpPost]
            public async Task<IActionResult> Login([FromBody] LoginDto dto)
            {
                var token = await _loginService.ValidateUserAsync(dto.UserName, dto.Password);

                if (token == null)
                {
                    return NotFound();
                }
                return Ok(token);
            }        
    }
}
