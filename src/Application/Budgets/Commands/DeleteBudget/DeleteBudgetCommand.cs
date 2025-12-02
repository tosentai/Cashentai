using FluentResults;
using MediatR;

namespace Application.Budgets.Commands.DeleteBudget;

public record DeleteBudgetCommand(Guid BudgetId) : IRequest<Result>;