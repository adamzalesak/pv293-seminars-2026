using FluentValidation;

namespace Kofi.Warehouse.Application.Features.Products.ChangeShelfLocation;

public class ChangeShelfLocationValidator : AbstractValidator<ChangeShelfLocationCommand>
{
    public ChangeShelfLocationValidator()
    {
        RuleFor(c => c.ShelfLocation).NotEmpty().MaximumLength(20);
    }
}
