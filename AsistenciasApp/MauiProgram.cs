using AsistenciasApp.Effects;
using AsistenciasApp.Services;
using AsistenciasApp.ViewModel.Login;
using AsistenciasApp.ViewModel.Menu;
using AsistenciasApp.ViewModel.Perfil;
using AsistenciasApp.Views.Login;
using AsistenciasApp.Views.Menu;
using AsistenciasApp.Views.Perfil;
using CommunityToolkit.Maui;
using AsistenciasApp.ViewModel.Registro;
using AsistenciasApp.Views.Registro;
using Microsoft.Extensions.Logging;


namespace AsistenciasApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkitCamera()
                .UsePrism(prism =>
                {
                    // Primero registra las pantallas y después abre la primera
                    prism.RegisterTypes(RegisterTypes)
                         .CreateWindow("NavigationPage/LoginPage", ex => Console.WriteLine("Error al navegar: " + ex));
                })
                .ConfigureEffects(effects =>
                {
#if ANDROID
                    effects.Add<SinBordeEffect, Platforms.Android.Effects.SinBordeEffectDroid>();
#elif IOS
                    effects.Add<SinBordeEffect, Platforms.iOS.Effects.SinBordeEffectIOS>();
#endif
                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Outfit-Regular.ttf", "Outfit");
                    fonts.AddFont("Outfit-SemiBold.ttf", "OutfitSemiBold");
                    fonts.AddFont("Outfit-Bold.ttf", "OutfitBold");
                    fonts.AddFont("fa-solid-900.ttf", "FASolid");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

        // Qué ViewModel le toca a cada pantalla
        private static void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<NavigationPage>();
            containerRegistry.RegisterForNavigation<LoginPage, LoginViewModel>();
            containerRegistry.RegisterForNavigation<MenuPrincipalPage, MenuPrincipalViewModel>();
            containerRegistry.RegisterForNavigation<RegistroPage, RegistroViewModel>();
            containerRegistry.RegisterForNavigation<PerfilPage, PerfilViewModel>();

            containerRegistry.RegisterSingleton<IAsistenciaService, AsistenciaServiceSimulado>();
        }
    }
}
