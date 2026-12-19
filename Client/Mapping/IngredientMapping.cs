using Client.DTOs;
using Core.Entities;

namespace Client.Mapping;

public static class IngredientMapping
{
    public static IngredientListDto MapTo(this SupplierIngredient supplierIngredient)
    {
        return new IngredientListDto
        {
            Id = supplierIngredient.IngredientId,
            SupplierIngredientId = supplierIngredient.Id,
            Name = supplierIngredient.Ingredient.Name,
            ItemNumber = supplierIngredient.ArticleNumber,
            Price = supplierIngredient.PricePerKg,
            Supplier = supplierIngredient.Supplier?.Name ?? "Saknas"
        };
    }
}
