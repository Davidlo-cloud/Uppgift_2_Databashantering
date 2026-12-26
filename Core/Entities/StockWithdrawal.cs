namespace Core.Entities;

public class StockWithdrawal : BaseEntity
{
    public int IngredientId { get; set; }
    public decimal QuantityKg { get; set; }
    public DateOnly WithdrawalDate { get; set; }
    public Ingredient Ingredient { get; set; } = null!;
}
