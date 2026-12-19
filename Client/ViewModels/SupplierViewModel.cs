using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Mapping;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class SupplierViewModel : ViewModelBase
{
    private readonly IGenericRepository<Supplier>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers { get; set; } = [];

    public SupplierViewModel()
    {
        PageTitle = "Leverantörer";
    }

    public SupplierViewModel(IGenericRepository<Supplier> repo)
    {
        _repo = repo;
        PageTitle = "Leverantörer";
        Init();
    }

    private async void Init()
    {
        await LoadSuppliers();
    }

    private async Task LoadSuppliers()
    {
        try
        {
            if (_repo is not null)
            {
                var entities = await _repo.ListAsync(
                    new SupplierSpecification());

                var suppliers = entities.Select(s => s.MapTo());

                Suppliers = new ObservableCollection<SupplierListDto>(
                    suppliers);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // [RelayCommand]
    // private async Task DeleteSupplier(int id)
    // {
    //     try
    //     {
    //         if (_repo is null) return;

    //         var supplier = await _repo.FindByIdAsync(id);

    //         if (supplier is null) return;

    //         _repo.Delete(supplier);

    //         if (await _repo.SaveAllAsync())
    //         {
    //             await LoadSuppliers();
    //         }
    //     }
    //     catch (Exception ex)
    //     {
    //         Console.WriteLine(ex.Message);
    //     }
    // }
}
