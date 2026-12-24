using AsistenciasApp.Dto;

namespace AsistenciasApp.ViewModel.Perfil
{
    public class PerfilViewModel : ViewModelBase
    {
        public string NombreUsuario { get; } = "";
        public string Inicial { get; } = "";
        public string IdUsuario { get; } = "";

        public string Dispositivo { get; } = DeviceInfo.Model;
        public string Version { get; } = AppInfo.VersionString;

        private string ubicacion = "";
        public string Ubicacion { get => ubicacion; set => SetProperty(ref ubicacion, value); }

        private string camara = "";
        public string Camara { get => camara; set => SetProperty(ref camara, value); }

        public DelegateCommand Regresa { get; }
        public DelegateCommand CierraSesion { get; }

        public PerfilViewModel(INavigationService navigationService, IPageDialogService pageDialogService)
            : base(navigationService, pageDialogService)
        {
            Regresa = new DelegateCommand(async () => await NavigationService.GoBackAsync());
            CierraSesion = new DelegateCommand(CerrarSesion);

            DtoUsuario? usuario = ObtenerUsuario();
            if (usuario != null && usuario.NOMBRE_USUARIO.Length > 0)
            {
                NombreUsuario = usuario.NOMBRE_USUARIO;
                Inicial = NombreUsuario.Substring(0, 1).ToUpper();
                IdUsuario = "ID de usuario " + usuario.ID_USUARIO;
            }
        }

        public override async void OnNavigatedTo(INavigationParameters parameters)
        {
            // Solo consulta los permisos; no muestra ninguna ventana
            Ubicacion = Texto(await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>());
            Camara = Texto(await Permissions.CheckStatusAsync<Permissions.Camera>());
        }

        private static string Texto(PermissionStatus estado)
        {
            return estado == PermissionStatus.Granted ? "Permitida" : "No permitida";
        }

        private async void CerrarSesion()
        {
            bool confirmar = await PageDialogService.DisplayAlertAsync(
                "Cerrar sesión", "¿Seguro que quieres salir?", "Sí, salir", "Cancelar");

            if (!confirmar)
                return;

            Preferences.Remove(ClaveUsuario);

            var resultado = await NavigationService.NavigateAsync("//NavigationPage/LoginPage");
            if (!resultado.Success)
                Console.WriteLine("Error al navegar: " + resultado.Exception);
        }
    }
}