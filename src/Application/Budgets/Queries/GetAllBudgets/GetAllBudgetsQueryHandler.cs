using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Budgets.Queries.GetAllBudgets;

public class GetAllBudgetsQueryHandler : IRequestHandler<GetAllBudgetsQuery, Result<List<BudgetDto>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllBudgetsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<BudgetDto>>> Handle(GetAllBudgetsQuery request, CancellationToken cancellationToken)
    {
        var budgets = await _context.Budgets
            .Where(b => b.UserId == request.UserId)
            .OrderByDescending(b => b.PeriodStart)
            .Select(b => new BudgetDto(
                b.Id,
                b.Amount,
                b.SpentAmount,
                b.PeriodType,
                b.PeriodStart,
                b.PeriodEnd,
                b.IsActive,
                b.Category.Name))
            .ToListAsync(cancellationToken);

        return Result.Ok(budgets);
    }
}