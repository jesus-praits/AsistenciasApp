using AsistenciasApp.Dto;
using AsistenciasApp.Services;

namespace AsistenciasApp.ViewModel.Asistencias
{
    public class AsistenciasViewModel : ViewModelBase
    {
        private readonly IAsistenciaService asistenciaService;

        private List<DtoAsistencia> todas = new();
       
        private string dibujado = ""; // lo que ya se ve en la lista

        // Lo que muestra la lista: semanas, y dentro de cada una sus días
        private List<SemanaAsistencia> semanas = new();
        public List<SemanaAsistencia> Semanas { get => semanas; set => SetProperty(ref semanas, value); }

        // "Todas", "Entrada" o "Salida". Decide qué botón se sombrea
        private string filtro = "Todas";
        public string Filtro { get => filtro; set => SetProperty(ref filtro, value); }

        private string dispositivo = "";
        public string Dispositivo { get => dispositivo; set => SetProperty(ref dispositivo, value); }

        public DelegateCommand<string> CambiaFiltro { get; }

        public AsistenciasViewModel(INavigationService navigationService, IPageDialogService pageDialogService,
                                    IAsistenciaService asistenciaService)
            : base(navigationService, pageDialogService)
        {
            this.asistenciaService = asistenciaService;
            CambiaFiltro = new DelegateCommand<string>(CambiarFiltro);
        }

        // Lo llama MenuPrincipalViewModel al abrir la pestaña
        public void Cargar()
        {
            todas = asistenciaService.ObtenerTodas();

            // Si nada cambió, la lista que ya está dibujada sigue sirviendo
            string actual = Resumir();
            if (actual == dibujado)
                return;

            dibujado = actual;
            Dispositivo = "Dispositivo: " + string.Join(", ", todas.Select(a => a.ID_DISPOSITIVO).Distinct());
            ArmarLista();
        }

        // Junta en un texto todo lo que se muestra, para saber si algo cambió
        private string Resumir()
        {
            string horasHoy = TextoHoras(asistenciaService.ObtenerHoras(DateTime.Today));
            var registros = todas.Select(a => $"{a.TIPO} {a.FECHA_HORA:s} {a.APROBADA_CON} {a.ID_DISPOSITIVO}");

            return $"{DateTime.Today:d} {horasHoy} " + string.Join("|", registros);
        }

        private async void CambiarFiltro(string nuevoFiltro)
        {
            if (nuevoFiltro == Filtro)
                return;

            Filtro = nuevoFiltro; // el botón se sombrea de inmediato

            // Deja que se dibuje el botón antes de armar la lista
            await Task.Delay(50);
            if (Filtro == nuevoFiltro) // no tocaron otro botón mientras tanto
                ArmarLista();
        }

        private void ArmarLista()
        {
            Semanas = todas
                .Where(a => Filtro == "Todas" || a.TIPO == Filtro)
                .GroupBy(a => a.FECHA_HORA.Date)          // junta los registros del mismo día
                .Select(CrearDia)
                .GroupBy(d => InicioDeSemana(d.Fecha))    // junta los días de la misma semana
                .Select(CrearSemana)
                .ToList();
        }

        private DiaAsistencia CrearDia(IGrouping<DateTime, DtoAsistencia> registros)
        {
            TimeSpan horas = asistenciaService.ObtenerHoras(registros.Key);

            return new DiaAsistencia
            {
                Fecha = registros.Key,
                Registros = registros.OrderBy(a => a.FECHA_HORA).ToList(),
                // Las horas solo tienen sentido si se ven la entrada y la salida
                Horas = Filtro == "Todas" && horas > TimeSpan.Zero ? TextoHoras(horas) : ""
            };
        }

        private SemanaAsistencia CrearSemana(IGrouping<DateTime, DiaAsistencia> dias)
        {
            DateTime estaSemana = InicioDeSemana(DateTime.Today);

            // Los días vienen del más reciente al más antiguo
            DateTime primero = dias.Last().Fecha;
            DateTime ultimo = dias.First().Fecha;

            string titulo = "Semana del " + dias.Key.ToString("d 'de' MMMM");
            string detalle = Rango(primero, ultimo);

            if (dias.Key == estaSemana)
            {
                titulo = "Esta semana";

                if (Filtro == "Todas")
                {
                    double minutos = dias.Sum(d => asistenciaService.ObtenerHoras(d.Fecha).TotalMinutes);
                    detalle = TextoHoras(TimeSpan.FromMinutes(minutos)) + " min";
                }
            }
            else if (dias.Key == estaSemana.AddDays(-7))
            {
                titulo = "Semana pasada";
            }

            return new SemanaAsistencia(dias) { Titulo = titulo, Detalle = detalle };
        }

        // Regresa el lunes de la semana de esa fecha
        private static DateTime InicioDeSemana(DateTime fecha)
        {
            int diasDesdeLunes = ((int)fecha.DayOfWeek + 6) % 7;
            return fecha.Date.AddDays(-diasDesdeLunes);
        }

        // Ejemplos: "14 al 18 dic", "30 nov al 4 dic", "4 dic"
        private static string Rango(DateTime primero, DateTime ultimo)
        {
            if (primero == ultimo)
                return ultimo.ToString("d MMM");

            string inicio = primero.Month == ultimo.Month ? primero.Day.ToString() : primero.ToString("d MMM");
            return inicio + " al " + ultimo.ToString("d MMM");
        }

        private static string TextoHoras(TimeSpan tiempo)
        {
            return $"{(int)tiempo.TotalHours} h {tiempo.Minutes:00}";
        }
    }
}