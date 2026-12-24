using Microsoft.Maui.Controls.Platform;
using UIKit;

namespace AsistenciasApp.Platforms.iOS.Effects
{
    public class SinBordeEffectIOS : PlatformEffect
    {
        protected override void OnAttached()
        {
            if (Control is UITextField campo)
                campo.BorderStyle = UITextBorderStyle.None;
        }

        protected override void OnDetached() { }
    }
}