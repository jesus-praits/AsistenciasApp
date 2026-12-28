using System.ComponentModel;
using AsistenciasApp.Helpers;
using AsistenciasApp.ViewModel.Menu;

namespace AsistenciasApp.Views.Menu
{
    public partial class MenuPrincipalPage : ContentPage
    {
        private const uint Duracion = 250; // milisegundos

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

        // Cuando la página recibe su ViewModel, empieza a escuchar sus cambios
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (BindingContext is MenuPrincipalViewModel vm)
                vm.PropertyChanged += ViewModelCambio;
        }

        private async void ViewModelCambio(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(MenuPrincipalViewModel.MostrarOpciones) || sender is not MenuPrincipalViewModel vm)
                return;

            if (vm.MostrarOpciones)
                await AbrirPanel();
            else
                await CerrarPanel(vm);
        }

        // Los dos botones salen del botón central
        private async Task AbrirPanel()
        {
            panelOpciones.IsVisible = true;
            panelOpciones.InputTransparent = false;
            BarraEstado.IconosClaros();

            await Task.WhenAll(
                panelOpciones.FadeToAsync(1, Duracion, Easing.CubicOut),
                Mover(opcionHuella, 0, 0, 1, Easing.CubicOut),
                Mover(opcionRostro, 0, 0, 1, Easing.CubicOut));
        }

        // La misma animación al revés: los botones regresan al botón central
        private async Task CerrarPanel(MenuPrincipalViewModel vm)
        {
            panelOpciones.InputTransparent = true; // mientras se cierra ya no recibe toques
            BarraEstado.IconosOscuros();

            await Task.WhenAll(
                panelOpciones.FadeToAsync(0, Duracion, Easing.CubicIn),
                Mover(opcionHuella, 90, 130, 0.2, Easing.CubicIn),
                Mover(opcionRostro, -90, 130, 0.2, Easing.CubicIn));

            // Se oculta al terminar, salvo que lo hayan vuelto a abrir
            if (!vm.MostrarOpciones)
                panelOpciones.IsVisible = false;
        }

        private static Task Mover(VisualElement opcion, double x, double y, double tamano, Easing ritmo)
        {
            return Task.WhenAll(
                opcion.TranslateToAsync(x, y, Duracion, ritmo),
                opcion.ScaleToAsync(tamano, Duracion, ritmo));
        }
    }
}