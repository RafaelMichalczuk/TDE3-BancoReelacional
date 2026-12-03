using Marketplace.Data;
using Marketplace.ViewModels;
using Marketplace.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Hosting;

namespace Marketplace;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                // A aplicação utiliza as fontes padrão da plataforma.
            });

        builder.Services.AddSingleton<DatabaseService>();

        builder.Services.AddTransient<ClientesViewModel>();
        builder.Services.AddTransient<ProdutosViewModel>();
        builder.Services.AddTransient<ComprasViewModel>();

        builder.Services.AddTransient<MenuPage>();
        builder.Services.AddTransient<ClientesPage>();
        builder.Services.AddTransient<ProdutosPage>();
        builder.Services.AddTransient<ComprasPage>();

        return builder.Build();
    }
}
