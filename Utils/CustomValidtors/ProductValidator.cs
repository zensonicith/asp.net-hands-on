using FluentValidation;
using MyWebApi.Domain.DTOs;

namespace MyWebApi.Utils.CustomValidtors
{
    public class ProductValidator : AbstractValidator<ProductDTO>
    {
        public ProductValidator()
        {
            RuleFor(p => p.ProductId)
                .NotEmpty().WithMessage("Product ID is required.")
                .GreaterThan(0).WithMessage("Product ID must be greater than zero.");
            RuleFor(p => p.ProductName)
                .NotEmpty().WithMessage("Product name is required.");
            RuleFor(p => p.Price)
                .GreaterThan(0.0m).WithMessage("Price must be greater than zero.");
        }
    }
}
