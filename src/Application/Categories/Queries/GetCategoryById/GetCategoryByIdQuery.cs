using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Categories.Queries.GetCategoryById;

public record GetCategoryByIdQuery(Guid CategoryId) : IRequest<Result<CategoryDto>>;

public record CategoryDto(
    Guid Id,
    string Name,
    CategoryType CategoryType,
    string? Icon,
    string? Color);