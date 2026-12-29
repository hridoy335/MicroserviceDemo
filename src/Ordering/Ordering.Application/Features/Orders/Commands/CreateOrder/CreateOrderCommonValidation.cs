using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ordering.Application.Features.Orders.Commands.CreateOrder
{
    public class CreateOrderCommonValidation : AbstractValidator<CreateOrderCommand>
    {
        public CreateOrderCommonValidation()
        {
            RuleFor(c=>c.UserName).NotEmpty().WithMessage("User name is required")
                .EmailAddress().WithMessage("UserName should be a valid email address");

            RuleFor(c => c.TotalPrice).GreaterThan(0).WithMessage("Total price should be greater than zero");

            RuleFor(c => c.FirstName).NotEmpty().WithMessage("First name is required");
            RuleFor(c=>c.EmailAddress).NotEmpty().WithMessage("Email address is required")
                .EmailAddress().WithMessage("Email address should be a valid email address");

        }
    }
}
