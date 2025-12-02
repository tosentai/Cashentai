using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Budgets.Commands.CreateBudget;

public record CreateBudgetCommand(
    Guid UserId,
    Guid CategoryId,
    decimal Amount,
    BudgetPeriodType PeriodType,
    DateTime PeriodStart,
    DateTime PeriodEnd) : IRequest<Result<Guid>>;