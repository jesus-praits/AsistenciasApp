using AsistenciasApp.Dto;
using AsistenciasApp.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace AsistenciasApp.ViewModel.Asistencias
{
    public class AsistenciasViewModel : ViewModelBase
    {
        private readonly IAsistenciaService asistenciaService;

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

        public AsistenciasViewModel(INavigationService navigationService, IPageDialogService pageDialogService,
                                    IAsistenciaService asistenciaService)
            : base(navigationService, pageDialogService)
        {
            this.asistenciaService = asistenciaService;
            MuestraEntradas = new DelegateCommand(() => Filtrar(true));
            MuestraSalidas = new DelegateCommand(() => Filtrar(false));
        }

        // Lo llama MenuPrincipalViewModel al abrir la pestaña
        public void Cargar()
        {
            todas = asistenciaService.ObtenerTodas();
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

    }
}
