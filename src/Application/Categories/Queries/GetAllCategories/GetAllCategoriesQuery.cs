using Domain.Enums;
using FluentResults;
using MediatR;

namespace Application.Categories.Queries.GetAllCategories;

public record GetAllCategoriesQuery(Guid UserId) : IRequest<Result<List<CategoryDto>>>;

public record CategoryDto(
    Guid Id,
    string Name,
    CategoryType CategoryType,
    string? Icon,
    string? Color,
    Guid? ParentCategoryId,
    string? ParentCategoryName);