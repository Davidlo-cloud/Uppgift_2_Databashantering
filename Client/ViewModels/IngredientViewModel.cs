using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Client.DTOs;
using Client.Mapping;
using CommunityToolkit.Mvvm.ComponentModel;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;

namespace Client.ViewModels;

public partial class IngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<SupplierIngredient>? _repo;

    [ObservableProperty]
    public partial ObservableCollection<IngredientListDto> Ingredients { get; set; } = [];
    public IngredientViewModel()
    {
        PageTitle = "Ingredienser";
    }

    public IngredientViewModel(
        IGenericRepository<SupplierIngredient> repo)
    {
        _repo = repo;
        PageTitle = "Råvaror";
        Init();
    }

     private async void Init()
    {
        await LoadIngredients();
    }

    private async Task LoadIngredients()
    {
        try
        {
            if (_repo is null) return;

            var entities = await _repo.ListAsync(new IngredientSpecification());

            var ingredients = entities.Select(i => i.MapTo());

            Ingredients = new ObservableCollection<IngredientListDto>(ingredients);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
