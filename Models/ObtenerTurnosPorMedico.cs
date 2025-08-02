namespace TurnosEmer.Models
{
    public class ObtenerTurnosPorMedico
    {
        public int UsuarioId { get; set; }
        public int MedicoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}
