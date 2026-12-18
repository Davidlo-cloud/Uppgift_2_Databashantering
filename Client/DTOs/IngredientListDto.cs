using Core.Entities;

namespace Client.DTOs;

public class IngredientListDto
{
    public int Id { get; set; }
    public decimal Price { get; set; }
    public required string ItemNumber { get; set; }
    public required string Name { get; set; }
    public required string Supplier { get; set; }

}
