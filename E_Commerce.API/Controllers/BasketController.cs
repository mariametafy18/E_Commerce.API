using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class BasketController : ApiBaseController
    {
        private readonly IBasketService basketService;

        public BasketController(IBasketService basketService)
        {
            this.basketService = basketService;
        }
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BasketDTO),StatusCodes.Status200OK)]
        public async Task<ActionResult<BasketDTO>> GetBasket(string id)
        {
            var result = await basketService.GetBasketAsync(id);
            return ToActionResult(result);
        }
        [HttpPost]
        public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasket(BasketDTO basket)
        {
            var result = await basketService.CreateOrUpdateBasketAsync(basket);
            return ToActionResult(result);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string id)
        {
            var result = await basketService.DeleteBasketAsync(id);
            return ToActionResult(result);
        }
    }
}
