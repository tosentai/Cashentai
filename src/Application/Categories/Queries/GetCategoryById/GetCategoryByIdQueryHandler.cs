using Application.Common.Interfaces;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Categories.Queries.GetCategoryById;

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, Result<CategoryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetCategoryByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<CategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .Where(c => c.Id == request.CategoryId)
            .Select(c => new CategoryDto(
                c.Id,
                c.Name,
                c.CategoryType,
                c.Icon,
                c.Color))
            .FirstOrDefaultAsync(cancellationToken);

        if (category == null)
        {
            return Result.Fail<CategoryDto>("Category not found");
        }

        return Result.Ok(category);
    }
}