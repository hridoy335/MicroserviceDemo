using AutoMapper;
using EventBus.Messages.Events;
using MassTransit;
using MediatR;
using Ordering.Application.Features.Orders.Commands.CreateOrder;

namespace Ordering.Api.EventBusConsumer
{
    public class BasketCheckoutConsumer : IConsumer<BasketCheckoutEvent>

    {
        IMediator _mediator;
        IMapper _mapper;
        ILogger<BasketCheckoutConsumer> _logger;
        public BasketCheckoutConsumer(IMapper mapper, IMediator mediator, 
            ILogger<BasketCheckoutConsumer> logger)
        {
            this._mapper = mapper;
            this._mediator = mediator;
            this._logger = logger;
        }
        public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
        {
            var orderData = _mapper.Map<CreateOrderCommand>(context.Message);
            bool isOrderConfirmed = await _mediator.Send(orderData);
            if (isOrderConfirmed)
            {
                _logger.LogInformation($"Order is created successfully for user: {context.Message.UserName}");
            }
            else
            {
                _logger.LogInformation($"Order creation failed for user: {context.Message.UserName}");
            }
        }

    }
}
