using AsistenciasApp.Dto;

namespace AsistenciasApp.ViewModel.Menu
{
    public class MenuLateralViewModel : ViewModelBase
    {
        private string nombreUsuario = "";
        public string NombreUsuario
        {
            get { return nombreUsuario; }
            set { SetProperty(ref nombreUsuario, value); }
        }

        public DelegateCommand CierraSesion { get; set; }
        public DelegateCommand<string> AbrePantalla { get; set; }

        public MenuLateralViewModel(INavigationService navigationService, IPageDialogService pageDialogService)
            : base(navigationService, pageDialogService)
        {
            CierraSesion = new DelegateCommand(CerrarSesion);
            AbrePantalla = new DelegateCommand<string>(AbrirPantalla);

            DtoUsuario? datos = ObtenerUsuario();
            if (datos != null)
                NombreUsuario = datos.NOMBRE_USUARIO;
        }

        private async void AbrirPantalla(string pantalla)
        {
            var resultado = await NavigationService.NavigateAsync("NavigationPage/" + pantalla);
            if (!resultado.Success)
                Console.WriteLine("Error al navegar: " + resultado.Exception);
        }

        private async void CerrarSesion()
        {
            Preferences.Remove(ClaveUsuario);

            var resultado = await NavigationService.NavigateAsync("//NavigationPage/LoginPage");
            if (!resultado.Success)
                Console.WriteLine("Error al navegar: " + resultado.Exception);
        }
    }
}
