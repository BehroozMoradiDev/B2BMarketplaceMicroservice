using FluentValidation;
using Order.Application.Features.Orders.Commands;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.CustomerId)
            .NotEmpty()
            .WithMessage("CustomerId is required.");

        RuleFor(x => x.Currency)
            .NotEmpty()
            .WithMessage("Currency is required.")
            .Length(3)
            .WithMessage("Currency must be exactly 3 characters.");

        RuleFor(x => x.Items)
            .NotNull()
            .NotEmpty()
            .WithMessage("Order must contain at least one item.");
        When(x => x.Items != null, () =>
        {
            RuleForEach(x => x.Items)
                .ChildRules(item =>
                {
                    item.RuleFor(x => x.ProductId)
                        .NotEmpty();

                    item.RuleFor(x => x.Quantity)
                        .GreaterThan(0);
                });
        });

        RuleFor(x => x.Items)
            .Must(items => items == null ||
                items.Select(x => x.ProductId).Distinct().Count() == items.Count)
            .WithMessage("Duplicate products are not allowed in an order.");
    }
}