#if ANDROID
using AndroidX.Core.View;
#endif

namespace AsistenciasApp.Helpers
{
    // Barras del sistema: la hora y los íconos de arriba, y la navegación de abajo (solo Android)
    public static class BarraEstado
    {
        // Para fondos oscuros, como el panel de registro
        public static void IconosClaros() => Cambiar(iconosOscuros: false);

        // Para fondos claros, como el login
        public static void IconosOscuros() => Cambiar(iconosOscuros: true);

        private static void Cambiar(bool iconosOscuros)
        {
#if ANDROID
            var ventana = Platform.CurrentActivity?.Window;
            if (ventana == null)
                return;

            // De Android 8 a 14 las barras traen color propio (colorPrimaryDark y negro).
            // Se hacen transparentes para que se vea la app; desde Android 15 ya son así.
            if (OperatingSystem.IsAndroidVersionAtLeast(26) && !OperatingSystem.IsAndroidVersionAtLeast(35))
            {
                ventana.SetStatusBarColor(Android.Graphics.Color.Transparent);
                ventana.SetNavigationBarColor(Android.Graphics.Color.Transparent);
            }

            var control = WindowCompat.GetInsetsController(ventana, ventana.DecorView);
            if (control != null)
            {
                control.AppearanceLightStatusBars = iconosOscuros;
                control.AppearanceLightNavigationBars = iconosOscuros;
            }
#endif
        }
    }
}