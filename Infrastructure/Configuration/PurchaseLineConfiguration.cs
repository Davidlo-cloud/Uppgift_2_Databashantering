using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class PurchaseLineConfiguration
    : IEntityTypeConfiguration<PurchaseLine>
{
    public void Configure(EntityTypeBuilder<PurchaseLine> builder)
    {
        builder.ToTable("purchaselines");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.PurchaseId)
            .HasColumnName("purchase_id");

        builder.Property(p => p.SupplierIngredientId)
            .HasColumnName("supplieringredient_id");

        builder.Property(p => p.QuantityKg)
            .HasColumnName("quantitykg")
            .HasPrecision(10, 3)
            .IsRequired();

        builder.Property(p => p.UnitPricePerKg)
            .HasColumnName("unitpriceperkg")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.HasOne(p => p.Purchase)
            .WithMany(p => p.PurchaseLines)
            .HasForeignKey(p => p.PurchaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.SupplierIngredient)
            .WithMany(p => p.PurchaseLines)
            .HasForeignKey(p => p.SupplierIngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}