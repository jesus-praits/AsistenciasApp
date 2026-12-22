using Android.Widget;
using Microsoft.Maui.Controls.Platform;

namespace AsistenciasApp.Platforms.Android.Effects
{
    public class SinBordeEffectDroid : PlatformEffect
    {
        protected override void OnAttached()
        {
            if (Control is EditText campo)
            {
                campo.Background = null; // quita la línea inferior de Android
                campo.SetPadding(0, campo.PaddingTop, campo.PaddingRight, campo.PaddingBottom);
            }
        }

        protected override void OnDetached() { }
    }
}
