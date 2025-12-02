using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Budgets.Queries.GetBudgetById;

public class GetBudgetByIdQueryHandler : IRequestHandler<GetBudgetByIdQuery, Result<BudgetDto>>
{
    private readonly IApplicationDbContext _context;

    public GetBudgetByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<BudgetDto>> Handle(GetBudgetByIdQuery request, CancellationToken cancellationToken)
    {
        var budget = await _context.Budgets
            .Where(b => b.Id == request.BudgetId)
            .Select(b => new BudgetDto(
                b.Id,
                b.Amount,
                b.SpentAmount,
                b.PeriodType,
                b.PeriodStart,
                b.PeriodEnd,
                b.IsActive,
                b.Category.Name))
            .FirstOrDefaultAsync(cancellationToken);

        if (budget == null)
        {
            return Result.Fail<BudgetDto>("Budget not found");
        }

        return Result.Ok(budget);
    }
}