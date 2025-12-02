using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Budgets.Queries.GetBudgetById;

public record GetBudgetByIdQuery(Guid BudgetId) : IRequest<Result<BudgetDto>>;

public record BudgetDto(
    Guid Id,
    decimal Amount,
    decimal SpentAmount,
    BudgetPeriodType PeriodType,
    DateTime PeriodStart,
    DateTime PeriodEnd,
    bool IsActive,
    string CategoryName);