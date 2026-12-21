using System;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddSupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly IGenericRepository<AddressType>? _addressTypeRepo;
    private readonly IGenericRepository<PostalCode>? _postalCodeRepo;
    private readonly IGenericRepository<City>? _cityRepo;
    private readonly MainViewModel? _mainViewModel;

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Contact { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;
    [ObservableProperty]
    public partial string AddressLine { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string PostalCode { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string City { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string AddressType { get; set; } = string.Empty;

    public AddSupplierViewModel()
    {
        PageTitle = "Lägg till leverantör";
    }

    public AddSupplierViewModel(
        IGenericRepository<Supplier> repo,
        IGenericRepository<AddressType> addressTypeRepo,
        IGenericRepository<PostalCode> postalCodeRepo,
        IGenericRepository<City> cityRepo,
        MainViewModel mainViewModel)
    {
        _supplierRepo = repo;
        _addressTypeRepo = addressTypeRepo;
        _postalCodeRepo = postalCodeRepo;
        _cityRepo = cityRepo;
        _mainViewModel = mainViewModel;

        PageTitle = "Lägg till leverantör";
    }

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (_supplierRepo is null) return;

            Supplier supplier = new()
            {
                Name = Name,
                Contact = Contact,
                Email = Email,
                Phone = Phone
            };

            var address = await CreateAddress();

            supplier.Addresses.Add(address);

            _supplierRepo.Add(supplier);

            if (await _supplierRepo.SaveAllAsync())
            {
                ClearData();
                _mainViewModel?.GoToSupplierCommand.Execute(null);
            }

        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private async Task<PostalCode> GetPostalCode()
    {
        var postalCodes = await _postalCodeRepo!.ListAllAsync();

        var postalCode = postalCodes.FirstOrDefault(p =>
            p.Code == PostalCode);

        if (postalCode is not null)
        {
            var city = await _cityRepo!.FindByIdAsync(postalCode.CityId);

            if (city is null || !city.Name.Equals(City, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Postnumret tillhör en annan stad.");
            }

            return postalCode;
        }

        return new PostalCode
        {
            Code = PostalCode,
            City = await GetCity()
        };
    }
    private async Task<City> GetCity()
    {
        var cities = await _cityRepo!.ListAllAsync();

        var city = cities.FirstOrDefault(c =>
            c.Name.Equals(City, StringComparison.OrdinalIgnoreCase));

        if (city is not null)
            return city;

        return new City
        {
            Name = City
        };
        
    }

    private async Task<AddressType> GetAddressType()
    {
        var addressTypes = await _addressTypeRepo!.ListAllAsync();

        var addressType = addressTypes.FirstOrDefault(a =>
            a.AddressTypeName.Equals(AddressType, StringComparison.OrdinalIgnoreCase));

        if (addressType is not null)
            return addressType;

        return new AddressType
        {
            AddressTypeName = AddressType
        };
    }

    private async Task<Address> CreateAddress()
{
    return new Address
    {
        AddressLine = AddressLine,
        PostalCode = await GetPostalCode(),
        AddressType = await GetAddressType()
    };
}

    [RelayCommand]
    private void Cancel()
    {
        ClearData();
        _mainViewModel?.GoToSupplierCommand.Execute(null);
    }

    private void ClearData()
    {
        Name = string.Empty;
        Contact = string.Empty;
        Email = string.Empty;
        Phone = string.Empty;
        AddressLine = string.Empty;
        PostalCode = string.Empty;
        City = string.Empty;
        AddressType = string.Empty;
    }
}
