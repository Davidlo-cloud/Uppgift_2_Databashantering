namespace Core.Entities;

public class SupplierIngredient : BaseEntity
{
    public required string ArticleNumber { get; set; }
    public decimal PricePerKg { get; set; }
    public int? SupplierId { get; set; }
    public int IngredientId { get; set; }
    public Supplier? Supplier { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
    public List<PurchaseLine> PurchaseLines { get; set; } = [];
}
