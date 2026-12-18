using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierIngredientConfiguration
    : IEntityTypeConfiguration<SupplierIngredient>
{
    public void Configure(EntityTypeBuilder<SupplierIngredient> builder)
    {
        builder.Property(i => i.ArticleNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.PricePerKg)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.HasOne(i => i.Supplier)
            .WithMany(s => s.SupplierIngredients)
            .HasForeignKey(i => i.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(i => i.Ingredient)
            .WithMany(i => i.SupplierIngredients)
            .HasForeignKey(i => i.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}