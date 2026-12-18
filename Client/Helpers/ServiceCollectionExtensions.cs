using System;
using Client.Enums;
using Client.Factories;
using Client.ViewModels;
using Core.Interfaces;
using Infrastructure.Repositories;





using Microsoft.Extensions.DependencyInjection;

namespace Client.Helpers;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection collection)
    {
        collection.AddScoped<MainViewModel>();
        collection.AddSingleton<PageViewFactory>();
        collection.AddTransient<HomeViewModel>();
        collection.AddTransient<IngredientViewModel>();
        collection.AddTransient<SupplierViewModel>();
        collection.AddTransient<UpdateIngredientViewModel>();
        collection.AddTransient<AddIngredientViewModel>();
        collection.AddTransient<AddSupplierViewModel>();

        collection.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        collection.AddSingleton<Func<PageViewsEnum, ViewModelBase>>(c => name => name switch
        {
            PageViewsEnum.Home => c.GetRequiredService<HomeViewModel>(),
            PageViewsEnum.Ingredients => c.GetRequiredService<IngredientViewModel>(),
            PageViewsEnum.Suppliers => c.GetRequiredService<SupplierViewModel>(),
            PageViewsEnum.UpdateIngredients => c.GetRequiredService<UpdateIngredientViewModel>(),
            PageViewsEnum.AddIngredients => c.GetRequiredService<AddIngredientViewModel>(),
            PageViewsEnum.AddSuppliers => c.GetRequiredService<AddSupplierViewModel>(),
            _ => throw new InvalidOperationException()
        });
    }
}
