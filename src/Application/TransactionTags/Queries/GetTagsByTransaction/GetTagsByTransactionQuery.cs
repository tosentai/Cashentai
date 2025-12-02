using FluentResults;
using MediatR;

namespace Application.TransactionTags.Queries.GetTagsByTransaction;

public record GetTagsByTransactionQuery(Guid TransactionId) : IRequest<Result<List<TagDto>>>;

public record TagDto(
    Guid Id,
    string Name,
    string Color);