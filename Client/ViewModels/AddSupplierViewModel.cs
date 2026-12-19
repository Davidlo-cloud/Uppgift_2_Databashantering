using System;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Mapping;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class AddSupplierViewModel : ViewModelBase
{
     private readonly IGenericRepository<Supplier>? _supplierRepo;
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
        MainViewModel mainViewModel)
    {
        _mainViewModel = mainViewModel;
        _supplierRepo = repo;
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

            _supplierRepo.Add(supplier);

            if (await _supplierRepo.SaveAllAsync())
            {
                ClearData();

                _mainViewModel?.GoToSupplierCommand.Execute(null);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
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
    }
}
