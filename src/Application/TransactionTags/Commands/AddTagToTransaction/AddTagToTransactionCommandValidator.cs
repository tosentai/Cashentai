using FluentValidation;

namespace Application.TransactionTags.Commands.AddTagToTransaction;

public class AddTagToTransactionCommandValidator : AbstractValidator<AddTagToTransactionCommand>
{
    public AddTagToTransactionCommandValidator()
    {
        RuleFor(x => x.TransactionId)
            .NotEmpty()
            .WithMessage("Transaction ID is required");

        RuleFor(x => x.TagId)
            .NotEmpty()
            .WithMessage("Tag ID is required");
    }
}