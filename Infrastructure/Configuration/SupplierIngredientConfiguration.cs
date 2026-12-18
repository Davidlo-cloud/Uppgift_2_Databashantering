using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierIngredientConfiguration 
    : IEntityTypeConfiguration<SupplierIngredient>
{
    public void Configure(EntityTypeBuilder<SupplierIngredient> builder)
    {
        builder.ToTable("supplieringredients");

        builder.Property(i => i.Id)
            .HasColumnName("id");

        builder.Property(i => i.ArticleNumber)
            .HasColumnName("articlenumber")
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(i => i.PricePerKg)
            .HasColumnName("priceperkg")
            .IsRequired()
            .HasPrecision(10, 2);

        builder.Property(i => i.SupplierId)
            .HasColumnName("supplier_id");

        builder.Property(i => i.IngredientId)
            .HasColumnName("ingredient_id");

        builder.HasOne(i => i.Supplier)
            .WithMany(s => s.SupplierIngredients)
            .HasForeignKey(i => i.SupplierId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(i => i.Ingredient)
            .WithMany(i => i.SupplierIngredients)
            .HasForeignKey(i => i.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}