using MediatR;
using Store.Domain.Abstractions;
using Store.Domain.Repositories;

namespace Store.Application.UseCases.Products.GetById;

public sealed class Handler(IProductRepository repository) : IRequestHandler<Command, Result<Response>>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(request.id, cancellationToken);

        return product is null
            ? Result.Failure<Response>(new Error("404", "Product not found."))
            : Result.Success(new Response(product.Id, product.Title));
    }
}