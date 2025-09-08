using Store.Domain.Abstractions;

namespace Store.Domain.Entities;

public class Product : Entity
{
	public string Title { get; private set; } = string.Empty;
}