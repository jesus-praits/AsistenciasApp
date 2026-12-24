using System.ComponentModel;
using AsistenciasApp.Helpers;
using AsistenciasApp.ViewModel.Menu;

namespace AsistenciasApp.Views.Menu
{
    public partial class MenuPrincipalPage : ContentPage
    {
        public MenuPrincipalPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            BarraEstado.IconosOscuros();
        }

        // Atrás de Android: si las opciones están abiertas, solo las cierra
        protected override bool OnBackButtonPressed()
        {
            if (BindingContext is MenuPrincipalViewModel vm && vm.MostrarOpciones)
            {
                vm.MostrarOpciones = false;
                return true;
            }

            return base.OnBackButtonPressed();
        }

        // Al mostrarse el panel, los dos botones salen del botón central
        private async void PanelOpcionesCambio(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(IsVisible) || !panelOpciones.IsVisible)
                return;

            await Task.WhenAll(Salir(opcionHuella, 90), Salir(opcionRostro, -90));
        }

        private static Task Salir(VisualElement opcion, double desdeX)
        {
            opcion.TranslationX = desdeX;
            opcion.TranslationY = 130;
            opcion.Scale = 0.2;

            return Task.WhenAll(
                opcion.TranslateToAsync(0, 0, 250, Easing.CubicOut),
                opcion.ScaleToAsync(1, 250, Easing.CubicOut));
        }
    }
}