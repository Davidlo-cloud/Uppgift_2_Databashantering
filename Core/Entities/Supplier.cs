namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public List<Address> Addresses { get; set; } = [];
    public List<SupplierIngredient> SupplierIngredients { get; set; } = [];
}
