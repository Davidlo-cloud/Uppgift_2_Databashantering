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

public partial class AddIngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<SupplierIngredient>? _repo;
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly MainViewModel? _mainViewModel;

    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ArticleNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial decimal PricePerKg { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers
        { get; set; } = [];

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }


    public AddIngredientViewModel()
    {
        PageTitle = "Lägg till råvara";
    }

    public AddIngredientViewModel(
        IGenericRepository<SupplierIngredient> repo,
        IGenericRepository<Supplier> supplierRepo,
        MainViewModel mainViewModel)
    {
        _repo = repo;
        _supplierRepo = supplierRepo;
        _mainViewModel = mainViewModel;

        PageTitle = "Lägg till råvara";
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
            if (_supplierRepo is null) return;

            var entities = await _supplierRepo.ListAsync(
                new SupplierSpecification());

            var suppliers = entities.Select(s => s.MapTo());

            Suppliers = new ObservableCollection<SupplierListDto>(
                suppliers);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (_repo is null) return;

            Ingredient ingredient = new()
            {
                Name = Name
            };

            SupplierIngredient supplierIngredient = new()
            {
                Ingredient = ingredient,
                SupplierId = SelectedSupplier?.Id,
                ArticleNumber = ArticleNumber,
                PricePerKg = PricePerKg
            };

            _repo.Add(supplierIngredient);

            if (await _repo.SaveAllAsync())
            {
                ClearData();
                _mainViewModel?.GoToIngredientCommand.Execute(null);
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
        _mainViewModel?.GoToIngredientCommand.Execute(null);
    }

    private void ClearData()
    {
        Name = string.Empty;
        ArticleNumber = string.Empty;
        PricePerKg = 0;
        SelectedSupplier = null;
    }
}
