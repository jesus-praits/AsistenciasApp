using AsistenciasApp.Helpers;

namespace AsistenciasApp.Views.Menu
{
    public partial class MenuLateralPage : FlyoutPage
    {
        public MenuLateralPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            BarraEstado.IconosClaros();
        }
    }
}
