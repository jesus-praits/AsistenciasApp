namespace AsistenciasApp.Dto
{
    public class DtoAsistencia
    {
        public String TIPO { get; set; } = "";
        public DateTime FECHA_HORA { get; set; }
        public String ID_DISPOSITIVO { get; set; } = "";
        public String APROBADA_CON { get; set; } = "";
    }
}
