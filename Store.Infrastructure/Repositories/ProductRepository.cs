using Microsoft.EntityFrameworkCore;
using Store.Domain.Entities;
using Store.Domain.Repositories;
using Store.Infrastructure.Data;

namespace Store.Infrastructure.Repositories;

public class ProductRepository(AppDbContext context) : IProductRepository
{
	public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
	 => context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
}
