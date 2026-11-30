using FluentValidation;

namespace Kofi.Warehouse.Application.Features.Products.RestockProduct;

public class RestockProductValidator : AbstractValidator<RestockProductCommand>
{
    public RestockProductValidator()
    {
        RuleFor(c => c.Quantity).GreaterThan(0);
        RuleFor(c => c.UnitCost).GreaterThan(0).Must(cost => decimal.Round(cost, 2) == cost)
            .WithMessage("'{PropertyName}' must have at most two decimal places.");
    }
}
