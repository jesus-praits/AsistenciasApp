using AsistenciasApp.Dto;

namespace AsistenciasApp.ViewModel.Menu
{
    public class MenuPrincipalViewModel : ViewModelBase
    {
        private string bienvenida = "";
        public string Bienvenida
        {
            get { return bienvenida; }
            set { SetProperty(ref bienvenida, value); }
        }

        public MenuPrincipalViewModel(INavigationService navigationService, IPageDialogService pageDialogService)
            : base(navigationService, pageDialogService)
        {
            DtoUsuario? datos = ObtenerUsuario();
            if (datos != null)
                Bienvenida = "Bienvenido, " + datos.NOMBRE_USUARIO;
        }
    }
}
