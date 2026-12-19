using Basket.API.Models;
using Basket.API.Repositories;
using CoreApiResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Basket.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BasketController : BaseController
    {
        private readonly IBasketRepository _basketRepository; 

        public BasketController(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ShoppingCart), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetBasket(string userName)
        {
            try
            {
                var basket = await _basketRepository.GetBasket(userName);
                if (basket == null)
                {
                    return CustomResult("Basket not found", basket ?? new ShoppingCart(userName));
                }
                return CustomResult("Basket retrieved successfully", basket);
            }
            catch (Exception ex)
            {
                return CustomResult($"An error occurred while retrieving the basket: {ex.Message}", null, HttpStatusCode.InternalServerError);
            }
           
        }

        [HttpPost]
        [ProducesResponseType(typeof(ShoppingCart), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateBasket([FromBody]ShoppingCart basket)
        {
            try
            {
                var updatedBasket = await _basketRepository.UpdateBasket(basket);
                return CustomResult("Basket updated successfully", updatedBasket);
            }
            catch (Exception ex)
            {
                return CustomResult($"An error occurred while updating the basket: {ex.Message}", null, HttpStatusCode.InternalServerError);
            }
        }

        [HttpDelete]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteBasket(string userName)
        {
            try
            {
                await _basketRepository.DeleteBasket(userName);
                return CustomResult("Basket deleted successfully", null);
            }
            catch (Exception ex)
            {
                return CustomResult($"An error occurred while deleting the basket: {ex.Message}", null, HttpStatusCode.InternalServerError);
            }
        }

    }
}
