using FluentValidation;

namespace Application.Budgets.Commands.CreateBudget;

public class CreateBudgetCommandValidator : AbstractValidator<CreateBudgetCommand>
{
    public CreateBudgetCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.CategoryId)
            .NotEmpty();

        RuleFor(x => x.Amount)
            .GreaterThan(0);

        RuleFor(x => x.PeriodStart)
            .NotEmpty();

        RuleFor(x => x.PeriodEnd)
            .NotEmpty()
            .GreaterThan(x => x.PeriodStart)
            .WithMessage("Period end must be after period start");
    }
}