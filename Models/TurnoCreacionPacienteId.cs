using Microsoft.AspNetCore.Mvc.Rendering;

namespace TurnosEmer.Models
{
    public class TurnoCreacionPacienteId: Turno
    {
        
        public IEnumerable<SelectListItem> Medicos { get; set; }

        public Paciente PacienteEncontrado { get; set; }

       // public int PacienteAnteriorId { get; set; }

        //public int PacienteAnteriorId { get; set; }
        public string UrlRetorno { get; set; }
    }
}
