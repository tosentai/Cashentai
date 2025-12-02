using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Budgets.Commands.UpdateBudget;

public class UpdateBudgetCommandHandler : IRequestHandler<UpdateBudgetCommand, Result>
{
    private readonly IApplicationDbContext _context;

    public UpdateBudgetCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result> Handle(UpdateBudgetCommand request, CancellationToken cancellationToken)
    {
        var budget = await _context.Budgets
            .FirstOrDefaultAsync(b => b.Id == request.BudgetId, cancellationToken);

        if (budget == null)
        {
            return Result.Fail("Budget not found");
        }

        budget.Update(request.Amount, request.PeriodStart, request.PeriodEnd);
        
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}