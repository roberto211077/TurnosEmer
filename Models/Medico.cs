using System.ComponentModel.DataAnnotations;

namespace TurnosEmer.Models
{
    public class Medico
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="El campo {0} es requerido")]
        public string Nombre { get; set; }

        [Required(ErrorMessage ="El campo {0} es requerido")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public int Dni { get; set; }

        //[Required(ErrorMessage = "El campo {0} es requerido")]
        public string Especialidad { get; set; }

        public int Estado { get; set; }

    }
}
