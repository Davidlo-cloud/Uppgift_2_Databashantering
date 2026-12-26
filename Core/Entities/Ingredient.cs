namespace Core.Entities;

public class Ingredient : BaseEntity
{
    public required string Name { get; set; }
    public List<SupplierIngredient> SupplierIngredients { get; set; } = [];
    public List<StockWithdrawal> StockWithdrawals { get; set; } = [];
}
