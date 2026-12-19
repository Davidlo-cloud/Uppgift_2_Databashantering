using System.Linq;
using Client.DTOs;
using Core.Entities;

namespace Client.Mapping;

public static class SupplierMapping
{
    public static SupplierListDto MapTo(this Supplier supplier)
    {
        var address = supplier.Addresses.FirstOrDefault();
        
        return new SupplierListDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            Email = supplier.Email,
            Phone = supplier.Phone,
            Address = address?.AddressLine ?? "Saknas",
            PostalCode = address?.PostalCode.Code ?? "Saknas",
            City = address?.PostalCode.City.Name ?? "Saknas"
        };
    }

    public static Supplier MapTo(this CreateSupplierDto dto)
    {
        return new Supplier
        {
            Name = dto.Name,
            Contact = dto.Contact,
            Email = dto.Email,
            Phone = dto.Phone
        };
    }
}
