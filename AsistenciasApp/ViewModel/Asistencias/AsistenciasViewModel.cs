using System;
using System.Collections.Generic;
using System.Text;
using AsistenciasApp.Dto;

namespace AsistenciasApp.ViewModel.Asistencias
{
    public class AsistenciasViewModel : ViewModelBase
    {

        private List<DtoAsistencia> todas = new();

        private List<DtoAsistencia> listaAsistencias = new();
        public List<DtoAsistencia> ListaAsistencias
        {
            get { return listaAsistencias; }
            set { SetProperty(ref listaAsistencias, value); }
        }

        // true = Entradas, false = Salidas. Decide qué botón se sombrea
        private bool verEntradas = true;
        public bool VerEntradas
        {
            get { return verEntradas; }
            set { SetProperty(ref verEntradas, value); }
        }

        public DelegateCommand MuestraEntradas { get; set; }
        public DelegateCommand MuestraSalidas { get; set; }

        public AsistenciasViewModel(INavigationService navigationService, IPageDialogService pageDialogService)
            : base(navigationService, pageDialogService)
        {
            MuestraEntradas = new DelegateCommand(() => Filtrar(true));
            MuestraSalidas = new DelegateCommand(() => Filtrar(false));
        }

        // Prism lo ejecuta cada vez que se llega a esta pantalla
        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            todas = ConsultarAsistencias();
            Filtrar(VerEntradas);
        }

        private void Filtrar(bool entradas)
        {
            VerEntradas = entradas;
            string tipo = entradas ? "Entrada" : "Salida";

            ListaAsistencias = todas
                .Where(a => a.TIPO == tipo)
                .OrderByDescending(a => a.FECHA_HORA)
                .ToList();
        }

        // simula al servidor: una entrada y una salida por cada día laboral
        private List<DtoAsistencia> ConsultarAsistencias()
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
