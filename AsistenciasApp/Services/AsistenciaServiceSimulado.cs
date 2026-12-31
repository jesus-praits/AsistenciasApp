using AsistenciasApp.Dto;

namespace AsistenciasApp.Services
{
    // Simula al servidor con datos de prueba
    public class AsistenciaServiceSimulado : IAsistenciaService
    {
        private readonly List<DtoAsistencia> asistencias = CrearDatosPrueba();

        public List<DtoAsistencia> ObtenerTodas()
        {
            return asistencias.OrderByDescending(a => a.FECHA_HORA).ToList();
        }

        // La más reciente de hoy de ese tipo, o null si no hay
        public DtoAsistencia? ObtenerDeHoy(string tipo)
        {
            return ObtenerTodas().FirstOrDefault(a => a.TIPO == tipo && a.FECHA_HORA.Date == DateTime.Today);
        }

        // Si lo último de hoy fue una entrada, sigue una salida
        public string SiguienteTipo()
        {
            DtoAsistencia? ultima = ObtenerTodas().FirstOrDefault(a => a.FECHA_HORA.Date == DateTime.Today);
            return ultima?.TIPO == "Entrada" ? "Salida" : "Entrada";
        }

        // Suma el tiempo entre cada entrada y su salida
        public TimeSpan ObtenerHoras(DateTime dia)
        {
            TimeSpan total = TimeSpan.Zero;
            DateTime? entrada = null;

            foreach (DtoAsistencia a in asistencias.Where(a => a.FECHA_HORA.Date == dia.Date).OrderBy(a => a.FECHA_HORA))
            {
                if (a.TIPO == "Entrada")
                {
                    entrada = a.FECHA_HORA;
                }
                else if (entrada != null)
                {
                    total += a.FECHA_HORA - entrada.Value;
                    entrada = null;
                }
            }

            // Si hoy falta la salida, cuenta hasta este momento
            if (entrada != null && dia.Date == DateTime.Today)
                total += DateTime.Now - entrada.Value;

            return total;
        }

        // Aquí se mandará al servidor; por ahora se guarda mientras la app esté abierta
        public void Registrar(DtoAsistencia asistencia)
        {
            asistencias.Add(asistencia);
        }


        // Una entrada y una salida por cada día laboral
        private static List<DtoAsistencia> CrearDatosPrueba()
        {
            var lista = new List<DtoAsistencia>();

            // Minutos que se suman a la hora base, para que no todas sean iguales
            int[] minutosEntrada = { 0, 12, 5, 27, 3, 41, 8 };
            int[] minutosSalida = { 2, 35, 10, 0, 48, 15 };

            for (int i = 1; i <= 20; i++)
            {
                DateTime dia = DateTime.Today.AddDays(-i);

                if (dia.DayOfWeek == DayOfWeek.Saturday || dia.DayOfWeek == DayOfWeek.Sunday)
                    continue;

                lista.Add(new DtoAsistencia
                {
                    TIPO = "Entrada",
                    FECHA_HORA = dia.AddHours(8).AddMinutes(minutosEntrada[i % minutosEntrada.Length]),
                    ID_DISPOSITIVO = "DISPOSITIVO-PRUEBA",
                    APROBADA_CON = i % 3 == 0 ? "Face ID" : "Huella"
                });

                lista.Add(new DtoAsistencia
                {
                    TIPO = "Salida",
                    FECHA_HORA = dia.AddHours(18).AddMinutes(minutosSalida[i % minutosSalida.Length]),
                    ID_DISPOSITIVO = "DISPOSITIVO-PRUEBA",
                    APROBADA_CON = i % 4 == 0 ? "Face ID" : "Huella"
                });
            }

            return lista;
        }
    }
}