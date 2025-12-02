using FluentValidation;

namespace Application.Budgets.Commands.UpdateBudget;

public class UpdateBudgetCommandValidator : AbstractValidator<UpdateBudgetCommand>
{
    public UpdateBudgetCommandValidator()
    {
        RuleFor(x => x.BudgetId)
            .NotEmpty();

        RuleFor(x => x.Amount)
            .GreaterThan(0);

        RuleFor(x => x.PeriodStart)
            .NotEmpty();

        RuleFor(x => x.PeriodEnd)
            .NotEmpty()
            .GreaterThan(x => x.PeriodStart);
    }
}