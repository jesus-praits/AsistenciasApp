namespace AsistenciasApp.ViewModel.Asistencias
{
    // Un grupo de la lista: es una lista de días que además tiene título
    public class SemanaAsistencia : List<DiaAsistencia>
    {
        public string Titulo { get; set; } = "";
        public string Detalle { get; set; } = "";

        public SemanaAsistencia(IEnumerable<DiaAsistencia> dias) : base(dias)
        {
        }
    }
}