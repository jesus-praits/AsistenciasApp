using AsistenciasApp.Dto;

namespace AsistenciasApp.Services
{
    public interface IAsistenciaService
    {
        List<DtoAsistencia> ObtenerTodas();
        DtoAsistencia? ObtenerDeHoy(string tipo);
        string SiguienteTipo();
        TimeSpan ObtenerHoras(DateTime dia);
        void Registrar(DtoAsistencia asistencia);
    }
}