using System.Threading.Tasks;
using Client.Factories;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Infrastructure.Data;

namespace Client.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly PageViewFactory? _pageViewFactory;
    private readonly  DagnyDbContext _context;

    [ObservableProperty]
    public partial ViewModelBase CurrentView { get; set; } = new();

    public MainViewModel()
    {
        
    }

    public MainViewModel(DagnyDbContext context, PageViewFactory pageViewFactory)
    {
        _context = context;
        _pageViewFactory = pageViewFactory;
        GoToHome();
    }

    [RelayCommand]
    private void GoToHome() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Home);
    [RelayCommand]
    private void GoToIngredient() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Ingredients);
    [RelayCommand]
    private void GoToSupplier() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.Suppliers);
    [RelayCommand]
    private void GoToAddIngredient() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.AddIngredients);
    [RelayCommand]
    private void GoToAddSupplier() => CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.AddSuppliers);
    [RelayCommand]
    private async Task GoToUpdateIngredient(int supplierIngredientId)
    {
        CurrentView = _pageViewFactory!.LoadPageViewModel(Enums.PageViewsEnum.UpdateIngredients);

        await ((UpdateIngredientViewModel)CurrentView).Init(supplierIngredientId);
    }
}
