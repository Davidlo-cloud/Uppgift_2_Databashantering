namespace Core.Entities;

public class Purchase : BaseEntity
{
    public DateOnly PurchaseDate { get; set; }
    public int? SupplierId { get; set; }

    public Supplier? Supplier { get; set; }
    public List<PurchaseLine> PurchaseLines { get; set; } = [];
}