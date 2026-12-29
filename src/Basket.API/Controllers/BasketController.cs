using AutoMapper;
using Basket.API.GrpcServices;
using Basket.API.Models;
using Basket.API.Repositories;
using CoreApiResponse;
using EventBus.Messages.Events;
using MassTransit;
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
        private readonly DiscountGrpcService _discountGrpcService;

        private readonly IPublishEndpoint _publishEndpoint;

        IMapper _mapper;

        public BasketController(IBasketRepository basketRepository, 
            DiscountGrpcService discountGrpcService, IPublishEndpoint publishEndpoint, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _discountGrpcService = discountGrpcService;
            _publishEndpoint = publishEndpoint;
            _mapper = mapper;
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
                foreach(var item in basket.Items)
                {
                    var discount = await _discountGrpcService.GetDiscount(item.ProductId);
                    if (discount != null)
                    {
                        item.Price -= discount.Amount;
                    }
                }
                //var updatedBasket = await _basketRepository.UpdateBasket(basket);
               // return CustomResult("Basket updated successfully", updatedBasket);
               return CustomResult("Basket modified done.", await _basketRepository.UpdateBasket(basket));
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


        [HttpPost]
        [ProducesResponseType(typeof(BasketCheckout), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> Checkout([FromBody] BasketCheckout basketCheckout)
        {
            var basket = await _basketRepository.GetBasket(basketCheckout.UserName);
            if (basket == null)
            {
                return CustomResult("Basket not found", null, HttpStatusCode.NotFound);
            }

            // send checkout event to rabbitmq
            var eventMessage= _mapper.Map<BasketCheckoutEvent>(basketCheckout);
            eventMessage.TotalPrice = basket.TotalPrice;
            await _publishEndpoint.Publish(eventMessage);

            // remove the basket
            await _basketRepository.DeleteBasket(basketCheckout.UserName);
            return CustomResult("Order has been placed successfully", null);
        }

    }
}
