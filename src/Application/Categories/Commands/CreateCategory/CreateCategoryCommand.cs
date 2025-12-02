using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(
    Guid UserId,
    string Name,
    CategoryType CategoryType,
    string? Icon,
    string? Color,
    Guid? ParentCategoryId) : IRequest<Result<Guid>>;