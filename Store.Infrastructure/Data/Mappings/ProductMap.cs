using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities;

namespace Store.Infrastructure.Data.Mappings;

public class ProductMap : IEntityTypeConfiguration<Product>
{
	public void Configure(EntityTypeBuilder<Product> builder)
	{
		builder.ToTable("Products");

		builder.HasKey(x => x.Id);

		builder.Property(x => x.Title)
			.IsRequired()
			.HasMaxLength(200)
			.HasColumnType("NVARCHAR");
	}
}
