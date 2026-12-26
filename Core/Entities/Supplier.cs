namespace Core.Entities;

public class Supplier : BaseEntity
{
    public required string Name { get; set; }
    public required string Contact { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }
    public List<Address> Addresses { get; set; } = [];
    public List<SupplierIngredient> SupplierIngredients { get; set; } = [];
    public List<Purchase> Purchases { get; set; } = [];
}
