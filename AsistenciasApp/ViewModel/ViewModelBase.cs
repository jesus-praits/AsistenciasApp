using AsistenciasApp.Dto;
using Newtonsoft.Json;

namespace AsistenciasApp.ViewModel
{
    public class ViewModelBase : BindableBase, IInitialize, INavigationAware, IDestructible
    {
        // Nombre con el que se guarda el usuario en el teléfono
        protected const string ClaveUsuario = "DatosUsuario";

        protected INavigationService NavigationService { get; private set; }
        protected IPageDialogService PageDialogService { get; private set; }

        public ViewModelBase(INavigationService navigationService, IPageDialogService pageDialogService)
        {
            NavigationService = navigationService;
            PageDialogService = pageDialogService;
        }

        public virtual void Initialize(INavigationParameters parameters) { }
        public virtual void OnNavigatedTo(INavigationParameters parameters) { }
        public virtual void OnNavigatedFrom(INavigationParameters parameters) { }
        public virtual void Destroy() { }

        // Preferences solo guarda datos simples: el usuario se guarda como texto JSON
        protected void GuardarUsuario(DtoUsuario usuario)
        {
            usuario.PASSWORD = ""; // la contraseña no se guarda en el teléfono
            Preferences.Set(ClaveUsuario, JsonConvert.SerializeObject(usuario));
        }

        protected DtoUsuario? ObtenerUsuario()
        {
            return JsonConvert.DeserializeObject<DtoUsuario>(Preferences.Get(ClaveUsuario, ""));
        }
    }
}
