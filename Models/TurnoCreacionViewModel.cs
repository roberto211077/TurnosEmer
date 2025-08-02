using Microsoft.AspNetCore.Mvc.Rendering;

namespace TurnosEmer.Models
{
    public class TurnoCreacionViewModel: Turno
    {
       
        public IEnumerable<SelectListItem>  Pacientes { get; set; }
        public IEnumerable<SelectListItem> Medicos { get; set; }

      //  public Paciente IdPaciente { get; set; }//creo que no va revisaaar

    }
}
