using AsistenciasApp.Dto;

namespace AsistenciasApp.Services
{
    public interface IAsistenciaService
    {
        List<DtoAsistencia> ObtenerTodas();
        DtoAsistencia? ObtenerDeHoy(string tipo);
        string SiguienteTipo();
    }
}