namespace TurnosEmer.Models
{
    public class TurnoActualizacionViewModel: TurnoCreacionViewModel
    {
        public int PacienteAnteriorId { get; set; }
        public int MedicoAnteriorId { get; set; }
        public string UrlRetorno { get; set; }

        public bool TurnoBorrado { get; set; }

    }
}
