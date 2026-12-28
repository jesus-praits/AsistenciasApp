using AsistenciasApp.Dto;

namespace AsistenciasApp.ViewModel.Asistencias
{
    public class DiaAsistencia
    {
        public DateTime Fecha { get; set; }
        public List<DtoAsistencia> Registros { get; set; } = new();
        public string Horas { get; set; } = "";
    }
}