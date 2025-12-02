using FluentResults;
using MediatR;

namespace Application.Budgets.Commands.UpdateBudget;

public record UpdateBudgetCommand(
    Guid BudgetId,
    decimal Amount,
    DateTime PeriodStart,
    DateTime PeriodEnd) : IRequest<Result>;