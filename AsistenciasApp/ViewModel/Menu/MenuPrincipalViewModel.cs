using System.Globalization;
using AsistenciasApp.Dto;
using AsistenciasApp.Services;
using AsistenciasApp.ViewModel.Asistencias;
using Prism.AppModel;

namespace AsistenciasApp.ViewModel.Menu
{
    public class MenuPrincipalViewModel : ViewModelBase, IPageLifecycleAware
    {
        private readonly IAsistenciaService asistenciaService;
        private readonly CultureInfo espanol = new("es-MX");
        private readonly string saludo = "Hola";

        // ViewModel de la pestaña Asistencias
        public AsistenciasViewModel Asistencias { get; }

        // ----- Encabezado -----
        public string Inicial { get; } = "";

        private string titulo = "";
        public string Titulo { get => titulo; set => SetProperty(ref titulo, value); }

        private string fecha = "";
        public string Fecha { get => fecha; set => SetProperty(ref fecha, value); }

        // ----- Pestaña elegida -----
        private bool enInicio = true;
        public bool EnInicio
        {
            get => enInicio;
            set
            {
                SetProperty(ref enInicio, value);
                RaisePropertyChanged(nameof(EnAsistencias)); // depende de EnInicio
            }
        }
        public bool EnAsistencias => !EnInicio;

        // ----- Resumen de hoy -----
        private string horasHoy = "0:00";
        public string HorasHoy { get => horasHoy; set => SetProperty(ref horasHoy, value); }

        private string horaEntrada = "Pendiente";
        public string HoraEntrada { get => horaEntrada; set => SetProperty(ref horaEntrada, value); }

        private string horaSalida = "Pendiente";
        public string HoraSalida { get => horaSalida; set => SetProperty(ref horaSalida, value); }

        // ----- Opciones que salen del botón central -----
        private bool mostrarOpciones;
        public bool MostrarOpciones { get => mostrarOpciones; set => SetProperty(ref mostrarOpciones, value); }

        private string tituloRegistrar = "";
        public string TituloRegistrar { get => tituloRegistrar; set => SetProperty(ref tituloRegistrar, value); }

        public DelegateCommand MuestraInicio { get; }
        public DelegateCommand MuestraAsistencias { get; }
        public DelegateCommand AbrePerfil { get; }
        public DelegateCommand AbreOpciones { get; }
        public DelegateCommand CierraOpciones { get; }
        public DelegateCommand<string> Registra { get; }

        public MenuPrincipalViewModel(INavigationService navigationService, IPageDialogService pageDialogService,
                                      IAsistenciaService asistenciaService, AsistenciasViewModel asistencias)
            : base(navigationService, pageDialogService)
        {
            this.asistenciaService = asistenciaService;
            Asistencias = asistencias;

            MuestraInicio = new DelegateCommand(() => CambiarPestana(true));
            MuestraAsistencias = new DelegateCommand(() => CambiarPestana(false));
            AbrePerfil = new DelegateCommand(AbrirPerfil);
            AbreOpciones = new DelegateCommand(AbrirOpciones);
            CierraOpciones = new DelegateCommand(() => MostrarOpciones = false);
            Registra = new DelegateCommand<string>(Registrar);

            DtoUsuario? datos = ObtenerUsuario();
            if (datos != null && datos.NOMBRE_USUARIO.Length > 0)
            {
                saludo = "Hola, " + datos.NOMBRE_USUARIO.Split(' ')[0]; // solo el primer nombre
                Inicial = datos.NOMBRE_USUARIO.Substring(0, 1).ToUpper();
            }
        }

        // Prism lo ejecuta cada vez que la pantalla aparece, también al regresar del perfil
        public void OnAppearing()
        {
            CambiarPestana(EnInicio);
        }

        // Lo pide la interfaz; aquí no se necesita
        public void OnDisappearing()
        {
        }

        private async void CambiarPestana(bool inicio)
        {
            EnInicio = inicio;
            Titulo = inicio ? saludo : "Asistencias";

            string hoy = DateTime.Today.ToString("dddd d 'de' MMMM", espanol);
            Fecha = char.ToUpper(hoy[0]) + hoy.Substring(1);

            if (inicio)
            {
                CargarResumen();
                return;
            }

            // Primero se ve la pestaña y después se prepara la lista
            await Task.Delay(50);
            Asistencias.Cargar();
        }

        private void CargarResumen()
        {
            DtoAsistencia? entrada = asistenciaService.ObtenerDeHoy("Entrada");
            DtoAsistencia? salida = asistenciaService.ObtenerDeHoy("Salida");

            // Si después de esa salida hubo otra entrada, falta la nueva salida
            if (entrada != null && salida != null && salida.FECHA_HORA < entrada.FECHA_HORA)
                salida = null;

            HoraEntrada = entrada?.FECHA_HORA.ToString("h:mm tt", espanol) ?? "Pendiente";
            HoraSalida = salida?.FECHA_HORA.ToString("h:mm tt", espanol) ?? "Pendiente";

            TimeSpan tiempo = asistenciaService.ObtenerHoras(DateTime.Today);
            HorasHoy = $"{(int)tiempo.TotalHours}:{tiempo.Minutes:00}";
        }

        private void AbrirOpciones()
        {
            TituloRegistrar = "Registrar " + asistenciaService.SiguienteTipo().ToLower();
            MostrarOpciones = true;
        }

        // Abre la pantalla de registro y le dice qué método eligió el usuario
        private async void Registrar(string metodo)
        {
            MostrarOpciones = false;

            var parametros = new NavigationParameters { { "Metodo", metodo } };
            var resultado = await NavigationService.NavigateAsync("RegistroPage", parametros);
            if (!resultado.Success)
                Console.WriteLine("Error al navegar: " + resultado.Exception);
        }

        private async void AbrirPerfil()
        {
            var resultado = await NavigationService.NavigateAsync("PerfilPage");
            if (!resultado.Success)
                Console.WriteLine("Error al navegar: " + resultado.Exception);
        }
    }
}