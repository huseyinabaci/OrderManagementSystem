using FluentValidation;

namespace OrderManagement.Application.Features.Order.Commands.CreateOrder
{
    /// <summary>
    /// Validator for the <see cref="CreateOrderCommand"/> that enforces business rules for order creation.
    /// </summary>
    public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateOrderCommandValidator"/> class.
        /// Configures validation rules for product details and price.
        /// </summary>
        public CreateOrderCommandValidator()
        {
            RuleFor(x => x.ProductDetails)
                .NotEmpty().WithMessage("Product Details is required.")
                .MaximumLength(500).WithMessage("Product Details cannot exceed 500 characters.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.");
        }
    }
}
