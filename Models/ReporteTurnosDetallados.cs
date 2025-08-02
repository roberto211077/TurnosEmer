namespace TurnosEmer.Models
{
    public class ReporteTurnosDetallados/*: PaginacionRespuesta*/
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public IEnumerable<TurnosPorFecha> TurnosAgrupados { get; set; }


        public class TurnosPorFecha
        {
            public DateTime FechaTurno { get; set; } //A que fecha corresponde los turnos ubicados aqui

          //  public int FechaTurnoDay { get; set; }
            public IEnumerable<Turno> Turnos { get; set; }
        }

        public bool VerTodosTurnos { get; set; }
    }
}
