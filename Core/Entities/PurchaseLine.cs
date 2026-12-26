namespace Core.Entities;

public class PurchaseLine : BaseEntity
{
    public int PurchaseId { get; set; }
    public int SupplierIngredientId { get; set; }

    public decimal QuantityKg { get; set; }
    public decimal UnitPricePerKg { get; set; }

    public Purchase Purchase { get; set; } = null!;

    public SupplierIngredient SupplierIngredient { get; set; } = null!;
}