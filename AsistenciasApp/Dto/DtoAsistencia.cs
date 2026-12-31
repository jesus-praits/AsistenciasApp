namespace AsistenciasApp.Dto
{
    public class DtoAsistencia
    {
        public int ID_USUARIO { get; set; }
        public String TIPO { get; set; } = "";
        public DateTime FECHA_HORA { get; set; }
        public String ID_DISPOSITIVO { get; set; } = "";
        public String APROBADA_CON { get; set; } = "";
        public double LATITUD { get; set; }
        public double LONGITUD { get; set; }
        public byte[] FOTO { get; set; } = Array.Empty<byte>(); 
    }
}
