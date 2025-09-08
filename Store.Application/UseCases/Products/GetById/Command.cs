using MediatR;
using Store.Domain.Abstractions;

namespace Store.Application.UseCases.Products.GetById;

public sealed record Command(Guid id) : IRequest<Result<Response>>;

