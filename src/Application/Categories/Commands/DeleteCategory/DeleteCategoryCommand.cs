using FluentResults;
using MediatR;

namespace Application.Categories.Commands.DeleteCategory;

public record DeleteCategoryCommand(Guid CategoryId) : IRequest<Result>;