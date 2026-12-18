namespace Client.DTOs;

public class UpdateIngredientDto
{
    public int SupplierIngredientId { get; set; }
    public int? SupplierId { get; set; }
    public decimal PricePerKg { get; set; }
}
