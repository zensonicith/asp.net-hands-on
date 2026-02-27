using FluentValidation;
using MyWebApi.Domain.DTOs;

namespace MyWebApi.Utils.CustomValidtors
{
    public class OrderValidator : AbstractValidator<OrderDTO>
    {
        public OrderValidator()
        {
            RuleFor(o => o.OrderId)
                .NotEmpty().WithMessage("Order ID is required.")
                .GreaterThan(0).WithMessage("Order ID must be greater than zero.");
            RuleFor(o => o.ProductId)
                .NotEmpty().WithMessage("Product ID is required.");
            RuleFor(o => o.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero.");

        }
    }
}
