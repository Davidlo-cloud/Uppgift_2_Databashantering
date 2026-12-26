using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("purchases");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.PurchaseDate)
            .HasColumnName("purchasedate")
            .IsRequired();

        builder.Property(p => p.SupplierId)
            .HasColumnName("supplier_id");

        builder.HasOne(p => p.Supplier)
            .WithMany(p => p.Purchases)
            .HasForeignKey(p => p.SupplierId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
