using AsistenciasApp.Dto;
using AsistenciasApp.Dto;
using AsistenciasApp.Helpers;

namespace AsistenciasApp.ViewModel.Login
{
    public class LoginViewModel : ViewModelBase
    {
        // Propiedades: la privada guarda, la pública se enlaza con la vista
        private string usuario = "";
        public string Usuario
        {
            get { return usuario; }
            set { SetProperty(ref usuario, value); }
        }

        private string contrasena = "";
        public string Contrasena
        {
            get { return contrasena; }
            set { SetProperty(ref contrasena, value); }
        }

        private bool isRunning;
        public bool IsRunning
        {
            get { return isRunning; }
            set { SetProperty(ref isRunning, value); }
        }

        // Comando: lo que ejecuta el botón
        public DelegateCommand ValidaSesion { get; set; }

        // Prism entrega aquí los servicios
        public LoginViewModel(INavigationService navigationService, IPageDialogService pageDialogService)
            : base(navigationService, pageDialogService)
        {
            ValidaSesion = new DelegateCommand(ValidarSesion);
        }

        private async void ValidarSesion()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Usuario) || string.IsNullOrWhiteSpace(Contrasena))
                {
                    await PageDialogService.DisplayAlertAsync("Aviso", "Ingresa usuario y contraseña", "OK");
                    return;
                }

                IsRunning = true;
                DtoUsuario? respuesta = await ConsultarUsuario();
                IsRunning = false;

                if (respuesta == null)
                {
                    await PageDialogService.DisplayAlertAsync("Error", "No hubo respuesta del servidor", "OK");
                    return;
                }

                if (respuesta.ID_USUARIO == 0)
                {
                    await PageDialogService.DisplayAlertAsync("Error", "Usuario o contraseña incorrectos", "OK");
                    return;
                }

                GuardarUsuario(respuesta);
                await PedirPermisos();
                var resultado = await NavigationService.NavigateAsync("//MenuLateralPage/NavigationPage/MenuPrincipalPage");
                if (!resultado.Success)
                    Console.WriteLine("Error al navegar: " + resultado.Exception);
            }
            catch (Exception e)
            {
                IsRunning = false;
                Console.WriteLine("Error: ValidarSesion " + e);
            }
        }

        // Pide ubicación y cámara; si falta alguno, ofrece abrir los ajustes
        private async Task PedirPermisos()
        {
            bool ubicacion = await Permisos.Pedir<Permissions.LocationWhenInUse>();
            bool camara = await Permisos.Pedir<Permissions.Camera>();

            if (ubicacion && camara)
                return;

            bool abrirAjustes = await PageDialogService.DisplayAlertAsync(
                "Permisos necesarios",
                "Para registrar tu asistencia se necesitan la ubicación precisa y la cámara.",
                "Abrir ajustes", "Ahora no");

            if (abrirAjustes)
                AppInfo.ShowSettingsUI();
        }

        // simula al servidor
        private async Task<DtoUsuario?> ConsultarUsuario()
        {
            await Task.Delay(1500);

            if (Usuario == "admin" && Contrasena == "1234")
                return new DtoUsuario { ID_USUARIO = 1, NOMBRE_USUARIO = "Usuario de prueba" };

            return new DtoUsuario();
        }
    }
}
