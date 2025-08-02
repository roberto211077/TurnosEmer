using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace TurnosEmer.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="El campo {0} es requerido")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Remote(action: "VerificarExistePaciente", controller:"Pacientes", AdditionalFields = nameof(Id))]
        public int Dni { get; set; }

        [Display(Name = "Numero de Afiliado")]
        public string NumeroAfiliado { get; set; }

        [Display(Name ="Obra Social")]
        public string ObraSocial { get; set; }

        public string Telefono { get; set; }

        [StringLength(maximumLength: 50, ErrorMessage = "La direccion no debe pasar de {1} caracteres")]
        public string Direccion { get; set; }

        [Display(Name = "Afiliado - Convenio")]
        public string AfiliadoConvenio { get; set; }

        internal IEnumerable<SelectListItem> Select(Func<object, SelectListItem> value)
        {
            throw new NotImplementedException();
        }

        public int Estado { get; set; }

      
    }
}
