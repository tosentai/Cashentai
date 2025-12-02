using Application.Common.Interfaces;
using Domain.Entities;
using FluentResults;
using MediatR;

namespace Application.Budgets.Commands.CreateBudget;

public class CreateBudgetCommandHandler : IRequestHandler<CreateBudgetCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context;

    public CreateBudgetCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateBudgetCommand request, CancellationToken cancellationToken)
    {
        var budget = Budget.Create(
            request.UserId,
            request.CategoryId,
            request.Amount,
            request.PeriodType,
            request.PeriodStart,
            request.PeriodEnd);

        _context.Budgets.Add(budget);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok(budget.Id);
    }
}