using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace TurnosEmer.Models
{
    public class Turno
    {
        public int Id { get; set; }     

        [Display(Name = "Paciente")]
        [Required(ErrorMessage = "El campo {0} es requerido")]
        public int PacienteId { get; set; }

        [Display(Name = "Medico")]
        [Required(ErrorMessage = "El campo {0} es requerido")]
        public int MedicoId { get; set; }

        [Display(Name = "Fecha Asignada")]
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [Remote(action: "VerificarExisteTurno", controller: "Turnos"/*, AdditionalFields = nameof(Id)*/)]
        public DateTime FechaAsignada { get; set; } = DateTime.Parse(DateTime.Now.ToString("g"));

        [Display(Name = "Observaciones")]
        [StringLength(maximumLength: 1000, ErrorMessage ="La nota no debe pasar de {1} caracteres")]
        public string Nota { get; set; }

        [Display(Name ="Consulta - Practica")]
        public string ConsultaPractica { get; set; }
        public double Coseguro { get; set; }

        public bool Borrado { get; set; }

        //Propiedades que vienen del SELECT de repositorioTurnos
        public string Medico { get; set; }
        public string Paciente { get; set; }

        public string MedicoNombre { get; set; }
        public string PacienteNombre { get; set; }
        public string ObraSocial { get; set; }
        public string AfiliadoConvenio { get; set; }
        public string Telefono { get; set; }
        public string NumeroAfiliado { get; set; }

    }
}
