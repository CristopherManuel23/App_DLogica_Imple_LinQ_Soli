using App_DLogica_Imple_LinQ_Soli.Services;
using Microsoft.Extensions.Logging;

namespace App_DLogica_Imple_LinQ_Soli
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

            // REGISTRO DE DEPENDENCIAS
            // -----------------------------------------------------------
            // Aquí registramos los servicios y ViewModels para que MAUI
            // pueda inyectarlos automáticamente cuando sean necesarios.
            //
            // Esto cumple el principio D (Dependency Injection) del SOLID.

            builder.Services.AddTransient<INumerosService, NumerosService>();
            builder.Services.AddTransient<NumerosParesViewModel>();
            builder.Services.AddTransient<MainPage>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
