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

public partial class UpdateIngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<SupplierIngredient>? _supplierIngredientRepo;
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly MainViewModel? _mainViewModel;

    private int _supplierIngredientId;

    [ObservableProperty]
    public partial string ArticleNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial decimal PricePerKg { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<SupplierListDto> Suppliers
        { get; set; } = [];

    [ObservableProperty]
    public partial SupplierListDto? SelectedSupplier { get; set; }

    public UpdateIngredientViewModel()
    {
        PageTitle = "Uppdatera råvara";
    }

    public UpdateIngredientViewModel(
        IGenericRepository<SupplierIngredient> repo,
        IGenericRepository<Supplier> supplierRepo,
        MainViewModel mainViewModel)
    {
        _supplierIngredientRepo = repo;
        _supplierRepo = supplierRepo;
        _mainViewModel = mainViewModel;

        PageTitle = "Uppdatera råvara";
    }

    public async Task Init(int id)
    {
        _supplierIngredientId = id;

        try
        {
            await LoadSuppliers();
            await LoadIngredient();
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }

    private async Task LoadSuppliers()
    {
        if (_supplierRepo is null) return;

        var entities = await _supplierRepo.ListAsync(new SupplierSpecification());

        var suppliers = entities.Select(s => s.MapTo());

        Suppliers = new ObservableCollection<SupplierListDto>(
            suppliers);
    }

    private async Task LoadIngredient()
    {
        if (_supplierIngredientRepo is null) return;

        var ingredient = await _supplierIngredientRepo.FindByIdAsync(_supplierIngredientId);

        if (ingredient is null)
        {
            System.Console.WriteLine("Råvaran kunde inte hittas");
            return;
        }

        ArticleNumber = ingredient.ArticleNumber;
        PricePerKg = ingredient.PricePerKg;

        SelectedSupplier = Suppliers.FirstOrDefault(s =>
            s.Id == ingredient.SupplierId);
    }

    [RelayCommand]
    private async Task Save()
    {
        try
        {
            if (_supplierIngredientRepo is null) return;

            if (PricePerKg <= 0)
            {
                System.Console.WriteLine("Priset måste vara större än 0.");
                return;
            }

            if (SelectedSupplier is null)
            {
                System.Console.WriteLine("Du måste välja en leverantör");
                return;
            }

            var ingredient = await _supplierIngredientRepo.FindByIdAsync(_supplierIngredientId);

            if (ingredient is null)
            {
                System.Console.WriteLine("Tomt");
                return;
            }

            ingredient.PricePerKg = PricePerKg;
            ingredient.SupplierId = SelectedSupplier.Id;

            _supplierIngredientRepo.Update(ingredient);

            if (await _supplierIngredientRepo.SaveAllAsync())
            {
                _mainViewModel?.GoToIngredientCommand.Execute(null);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        _mainViewModel?.GoToIngredientCommand.Execute(null);
    }
}
