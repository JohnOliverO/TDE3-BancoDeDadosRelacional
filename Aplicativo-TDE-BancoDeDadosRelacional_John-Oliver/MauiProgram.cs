using Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Services;
using Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.ViewModels;
using Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Views;
using Microsoft.Extensions.Logging;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();

            builder.Services.AddSingleton<DatabaseService>();

            builder.Services.AddTransient<ClienteViewModel>();
            builder.Services.AddTransient<ProdutoViewModel>();
            builder.Services.AddTransient<CompraViewModel>();

            builder.Services.AddTransient<ClientesPage>();
            builder.Services.AddTransient<ProdutosPage>();
            builder.Services.AddTransient<ComprasPage>();
#endif

            return builder.Build();
        }
    }
}
