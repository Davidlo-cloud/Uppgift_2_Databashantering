using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class StockWithdrawalConfiguration
    : IEntityTypeConfiguration<StockWithdrawal>
{
    public void Configure(EntityTypeBuilder<StockWithdrawal> builder)
    {
        builder.ToTable("stockwithdrawals");

        builder.Property(s => s.Id)
            .HasColumnName("id");

        builder.Property(s => s.IngredientId)
            .HasColumnName("ingredient_id");

        builder.Property(s => s.QuantityKg)
            .HasColumnName("quantitykg")
            .HasPrecision(10, 3)
            .IsRequired();

        builder.Property(s => s.WithdrawalDate)
            .HasColumnName("withdrawaldate")
            .IsRequired();

        builder.HasOne(s => s.Ingredient)
            .WithMany(s => s.StockWithdrawals)
            .HasForeignKey(s => s.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}