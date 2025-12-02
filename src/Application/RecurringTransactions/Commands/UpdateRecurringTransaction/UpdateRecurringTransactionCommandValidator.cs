using FluentValidation;

namespace Application.RecurringTransactions.Commands.UpdateRecurringTransaction;

public class UpdateRecurringTransactionCommandValidator : AbstractValidator<UpdateRecurringTransactionCommand>
{
    public UpdateRecurringTransactionCommandValidator()
    {
        RuleFor(x => x.RecurringTransactionId)
            .NotEmpty();

        RuleFor(x => x.Amount)
            .GreaterThan(0);

        RuleFor(x => x.NextOccurrence)
            .NotEmpty();
    }
}