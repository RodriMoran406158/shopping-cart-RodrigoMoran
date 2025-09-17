using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using shopping_cart_RodrigoMoran406158.Domain;
using shopping_cart_RodrigoMoran406158.Dtos;
using shopping_cart_RodrigoMoran406158.Repositories;

namespace shopping_cart_RodrigoMoran406158.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {   
        private readonly IShoppingCartRepository _shoppingCartRepository;
        private readonly IMapper _mapper;
        public ProductController(IShoppingCartRepository shoppingCartRepository,
            IMapper mapper)
        {
            _shoppingCartRepository = shoppingCartRepository;
            _mapper = mapper;
        }
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Post([FromBody] ProductDto dto)
        {
            Product product = _mapper.Map<ProductDto, Product>(dto);
            var response = await _shoppingCartRepository.CreateAsync(product);
            return Ok(dto);
        }
        [HttpGet]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Get()
        {
            var products = await _shoppingCartRepository.GetAllAsync();
            return Ok(products);
        }
        [HttpPut]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Put([FromBody] Product dto)
        {
            var response = await _shoppingCartRepository.UpdateAsync(dto);
            return Ok(response);
        }
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> Put([FromRoute] int id)
        {
            var response = await _shoppingCartRepository.DeleteAsync(id);
            if(response == false)
            {
                return Ok("No se ha podido eliminar el producto");
            }
            return Ok("Se ha eliminado el producto");
        }
    }
}
