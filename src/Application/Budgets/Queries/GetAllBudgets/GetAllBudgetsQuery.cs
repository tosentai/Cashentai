using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Budgets.Queries.GetAllBudgets;

public record GetAllBudgetsQuery(Guid UserId) : IRequest<Result<List<BudgetDto>>>;

public record BudgetDto(
    Guid Id,
    decimal Amount,
    decimal SpentAmount,
    BudgetPeriodType PeriodType,
    DateTime PeriodStart,
    DateTime PeriodEnd,
    bool IsActive,
    string CategoryName);