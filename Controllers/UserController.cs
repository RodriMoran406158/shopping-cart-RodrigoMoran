using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using shopping_cart_RodrigoMoran406158.Dtos;
using shopping_cart_RodrigoMoran406158.Services.Users;

namespace shopping_cart_RodrigoMoran406158.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly IUserProfileService _userProfileService;
        private readonly IMapper _mapper;
        public UserController(IUserProfileService userProfileService,
            IMapper mapper)
        {
            _userProfileService = userProfileService;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<ActionResult<UserDto>> GetProfile()
        {
            var user = await _userProfileService.GetUserAsync();
            var dto = _mapper.Map<UserDto>(user);

            if (user == null)
            {
                return NotFound();
            }
            return Ok(dto);
        }
    }
}
