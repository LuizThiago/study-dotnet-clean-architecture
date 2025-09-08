using MediatR;

using Store.Domain.Abstractions;
using Store.Domain.Repositories;
using Store.Domain.Specifications.Products;

namespace Store.Application.UseCases.Products.GetById;

public sealed class Handler(IProductRepository repository) : IRequestHandler<Command, Result<Response>>
{
    public async Task<Result<Response>> Handle(Command request, CancellationToken cancellationToken = default)
    {
        var specification = new GetProductByIdSpecification(request.id);
        var product = await repository.GetByIdAsync(specification, cancellationToken);

        return product is null
            ? Result.Failure<Response>(new Error("404", "Product not found."))
            : Result.Success(new Response(product.Id, product.Title));
    }
}