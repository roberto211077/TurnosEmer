using Dapper;
using Microsoft.Data.SqlClient;
using TurnosEmer.Models;

namespace TurnosEmer.Servicios
{
    public interface IRepositorioTurnos
    {
        Task Actualizar(Turno turno);
        Task Borrar(int id);
       // Task<int> Contar(DateTime fechaInicio, DateTime fechaFin);
        Task Crear(Turno turno);
        Task<bool> Existe(int medicoId, DateTime fechaAsignada/*, int id = 0*/);
        Task<Turno> ObtenerPorId(int id);
        Task<IEnumerable<Turno>> ObtenerPorMedicoId(ObtenerTurnosPorMedico modelo);
        Task<IEnumerable<Turno>> ObtenerPorUsuarioId(ParametroObtenerTurnosPorUsuario modelo/*, PaginacionViewModel paginacion*/);
    }
    public class RepositorioTurnos: IRepositorioTurnos
    {
        private readonly string connectionString;

        //Constructor
        public RepositorioTurnos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        //Dar de Alta el turno 
        public async Task Crear(Turno turno)
        {           
            
            using var connection = new SqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>("Turnos_Insertar",
                new
                {   
                    turno.PacienteId,
                    turno.MedicoId,
                    turno.FechaAsignada,
                    turno.Nota,
                    turno.ConsultaPractica,
                    turno.Coseguro
                },
                commandType: System.Data.CommandType.StoredProcedure);

            turno.Id = id;
        }

        //Verificar si el turno ya fue asignado
        public async Task<bool> Existe(int medicoId, DateTime fechaAsignada/*, int id = 0*/)
        {
            using var connetion = new SqlConnection(connectionString);
            var existe = await connetion.QueryFirstOrDefaultAsync<int>(@"SELECT 1
                                                                        FROM Turnos
                                                                        WHERE MedicoId = @medicoId AND FechaAsignada=@fechaAsignada;",
                                                                        new { medicoId, fechaAsignada/*, id*/ });
            return existe == 1;
        }

        //WHERE MedicoId = @medicoId AND FechaAsignada=@fechaAsignada AND Id <> @id

        //Obtener Turnos por Medico con Fecha inicio y Fin
        public async Task<IEnumerable<Turno>> ObtenerPorMedicoId(ObtenerTurnosPorMedico modelo)
        {
            using var connection = new SqlConnection(connectionString); 
            return await connection.QueryAsync<Turno>(@"SELECT t.Id, t.FechaAsignada, med.Apellido as Medico, pac.Apellido as Paciente,
                                                                med.Nombre as MedicoNombre, pac.Nombre as PacienteNombre, pac.ObraSocial, pac.AfiliadoConvenio, t.ConsultaPractica,
																t.Coseguro, t.Nota, pac.Telefono, pac.NumeroAfiliado
                                                      FROM Turnos t
                                                      INNER JOIN Medicos med
                                                      ON med.Id = t.MedicoId
                                                      INNER JOIN Pacientes pac
                                                      ON pac.Id = t.PacienteId
                                                      WHERE t.MedicoId = @MedicoId
                                                      AND FechaAsignada >= @FechaInicio AND FechaAsignada < @FechaFin AND pac.Estado = 1
                                                      Order by t.fechaAsignada", modelo);//AND FechaAsignada BETWEEN @FechaInicio AND @FechaFin    
        }


        //Obtener Turnos por Usuario con Fecha inicio y Fin
        public async Task<IEnumerable<Turno>> ObtenerPorUsuarioId(ParametroObtenerTurnosPorUsuario modelo/*,PaginacionViewModel paginacion*/)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Turno>(@$"SELECT t.Id, t.FechaAsignada, med.Apellido as Medico, pac.Apellido as Paciente,
                                                                med.Nombre as MedicoNombre, pac.Nombre as PacienteNombre, pac.ObraSocial, pac.AfiliadoConvenio, t.ConsultaPractica,
																t.Coseguro, t.Nota, pac.Telefono, pac.NumeroAfiliado
                                                      FROM Turnos t
                                                      INNER JOIN Medicos med
                                                      ON med.Id = t.MedicoId
                                                      INNER JOIN Pacientes pac
                                                      ON pac.Id = t.PacienteId
                                                      WHERE FechaAsignada >= @FechaInicio AND FechaAsignada < @FechaFin AND pac.Estado = 1 AND med.Estado = 1
                                                      Order by t.fechaAsignada
                                                      ", modelo);// WHERE FechaAsignada BETWEEN @FechaInicio AND @FechaFin
                                                                 //OFFSET {paginacion.RecordsASaltar} ROWS FETCH NEXT {paginacion.RecordsPorPagina} ROWS ONLY
        }

        //public async Task<int> Contar(DateTime fechaInicio, DateTime fechaFin)//es de Paginacion
        //{
        //    using var connection = new SqlConnection(connectionString);
        //    return await connection.ExecuteScalarAsync<int>(@"SELECT COUNT(*)
        //                                                    FROM Turnos t
        //                                                    INNER JOIN Medicos med
        //                                                    ON med.Id = t.MedicoId
        //                                                    INNER JOIN Pacientes pac
        //                                                    ON pac.Id = t.PacienteId
        //                                                    WHERE FechaAsignada >= @FechaInicio AND FechaAsignada < @FechaFin", new { fechaInicio, fechaFin });//WHERE FechaAsignada BETWEEN @FechaInicio AND @FechaFin
        //}

        //Editar Turno
        public async Task Actualizar(Turno turno)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("Turnos_Actualizar",
                new
                {
                    turno.Id,
                    //turno.UsuarioId,
                    turno.PacienteId,
                    turno.MedicoId,
                    turno.FechaAsignada,
                    turno.Nota,
                    turno.ConsultaPractica,
                    turno.Coseguro

                }, commandType: System.Data.CommandType.StoredProcedure);
        }


        //Obtener un turno por ID de turno
        public async Task<Turno> ObtenerPorId(int id/*, int usuarioId*/)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Turno>(@"Select *
                                                                    From Turnos 
                                                                    WHERE Id = @id", new { id});
           
        }

        //Borrar Turno
        public async Task Borrar(int id)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync("Turnos_Borrar",
                new { id }, commandType: System.Data.CommandType.StoredProcedure);
        }


        //Borrado logico Turno
        //public async Task BorradoLogico(int id)
        //{
        //    using var connection = new SqlConnection(connectionString);
        //    await connection.ExecuteAsync("Turnos_Borrado_Logico",
        //        new { id }, commandType: System.Data.CommandType.StoredProcedure);
        //}

    }
}
