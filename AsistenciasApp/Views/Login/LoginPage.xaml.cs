using AsistenciasApp.Helpers;

namespace AsistenciasApp.Views.Login
{
    public partial class LoginPage : ContentPage
    {
        // Íconos de Font Awesome
        private const string OjoTachado = "\uf070"; // fa-eye-slash: contraseña oculta
        private const string OjoAbierto = "\uf06e"; // fa-eye: contraseña visible

        public LoginPage()
        {
            InitializeComponent();
            lblVersion.Text = "Versión " + AppInfo.VersionString;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            BarraEstado.IconosOscuros();
        }

        private void AlternarContrasena(object? sender, TappedEventArgs e)
        {
            txtContrasena.IsPassword = !txtContrasena.IsPassword;
            lblOjo.Text = txtContrasena.IsPassword ? OjoTachado : OjoAbierto;
        }

        private async void BotonPresionado(object? sender, TappedEventArgs e)
        {
            if (sender is not VisualElement boton)
                return;

            await boton.FadeToAsync(0.6, 80);
            await boton.FadeToAsync(1, 80);
        }
    }
}
