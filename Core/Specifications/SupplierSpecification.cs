using Core.Entities;

namespace Core.Specifications;

public class SupplierSpecification : BaseSpecification<Supplier>
{
    public SupplierSpecification()
    {
        AddInclude("Addresses.PostalCode.City");
        AddInclude("Addresses.AddressType");

        AddOrderByAscending(s => s.Name);
    }
}
