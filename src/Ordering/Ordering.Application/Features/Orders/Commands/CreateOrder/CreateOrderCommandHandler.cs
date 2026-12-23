using AutoMapper;
using MediatR;
using Ordering.Application.Contacts.Infrastructure;
using Ordering.Application.Contacts.Persistence;
using Ordering.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ordering.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, bool>
    {
        IOrderRepository _orderRepository;
        IMapper _mapper;
        IEmailService _emailService;
        public CreateOrderCommandHandler(IOrderRepository orderRepository, IMapper mapper, IEmailService emailService)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<bool> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var order = _mapper.Map<Order>(request);
            order.CreatedBy = "1";
            order.CreatedDate = DateTime.Now;
            bool isOrderPlaced =await _orderRepository.AddAsync(order);
            if (isOrderPlaced)
            {
                //Send Email to User
                var email = new Models.EmailMessage()
                {
                    To = request.EmailAddress,
                    Body = $"Order was created successfully",
                    Subject = "Order was created"
                };
                await _emailService.SendEmailAsync(email);
            }
            else
            {
                throw new Exception("Order could not be placed");
            }
            return isOrderPlaced;
        }
    }
}
