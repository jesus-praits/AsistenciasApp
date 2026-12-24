using AsistenciasApp.Helpers;

namespace AsistenciasApp.Views.Perfil;

public partial class PerfilPage : ContentPage
{
    public PerfilPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BarraEstado.IconosOscuros();
    }
}