using System;
using System.Collections.ObjectModel;
using System.Data.Common;
using System.Threading.Tasks;
using Client.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Core.Entities;
using Core.Interfaces;

namespace Client.ViewModels;

public partial class UpdateIngredientViewModel : ViewModelBase
{
    private readonly IGenericRepository<Ingredient>? _ingredientRepo;
    private readonly IGenericRepository<Supplier>? _supplierRepo;
    private readonly MainViewModel? _mainViewModel;

    private int _ingredientId;

    [ObservableProperty]
    public partial UpdateIngredientDto Ingredient { get; set; } = new();
    

    public UpdateIngredientViewModel()
    {
        
    }

    public UpdateIngredientViewModel(IGenericRepository<Ingredient> ingredientRepo)
    {
        _ingredientRepo = ingredientRepo;
        PageTitle = "Uppdatera ingredient";
    }

    public async Task Init(int id)
    {
        _ingredientId = id;


        try
        {
            
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
