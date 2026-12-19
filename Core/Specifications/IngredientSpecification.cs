using Core.Entities;

namespace Core.Specifications;

public class IngredientSpecification : BaseSpecification<SupplierIngredient>
{
    public IngredientSpecification()
    {
        AddInclude(i => i.Ingredient);
        AddInclude(i => i.Supplier!);

        AddOrderByAscending(i => i.Ingredient.Name);
    }
}
