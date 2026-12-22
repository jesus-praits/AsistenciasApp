#if ANDROID
using AndroidX.Core.View;
#endif

namespace AsistenciasApp.Helpers
{
    // Color de la hora y los íconos de la barra de estado (solo Android)
    public static class BarraEstado
    {
        // Para fondos oscuros, como la barra azul marino
        public static void IconosClaros() => Cambiar(iconosOscuros: false);

        // Para fondos claros, como el login
        public static void IconosOscuros() => Cambiar(iconosOscuros: true);

        private static void Cambiar(bool iconosOscuros)
        {
#if ANDROID
            var ventana = Platform.CurrentActivity?.Window;
            if (ventana == null)
                return;

            var control = WindowCompat.GetInsetsController(ventana, ventana.DecorView);
            if (control != null)
                control.AppearanceLightStatusBars = iconosOscuros;
#endif
        }
    }
}
