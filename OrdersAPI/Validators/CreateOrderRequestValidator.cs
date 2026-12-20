using FluentValidation;
using OrdersAPI.Models.Request;

namespace OrdersAPI.Validators
{
    public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator() 
        {
            RuleFor(x => x.Items)
                .NotNull()
                .Must(items => items != null && items.Count > 0)
                .WithMessage("Items must contain atleast 1 element");
        }    
    }
}
