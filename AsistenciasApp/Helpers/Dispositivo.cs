namespace AsistenciasApp.Helpers
{
    // Identificador del teléfono desde donde se registra
    public static class Dispositivo
    {
        public static string ObtenerId()
        {
#if ANDROID
            return Android.Provider.Settings.Secure.GetString(
                Android.App.Application.Context.ContentResolver,
                Android.Provider.Settings.Secure.AndroidId) ?? "";
#elif IOS
            return UIKit.UIDevice.CurrentDevice.IdentifierForVendor?.ToString() ?? "";
#else
            return "";
#endif
        }
    }
}