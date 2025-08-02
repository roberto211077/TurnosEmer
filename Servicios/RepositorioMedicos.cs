using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Diagnostics;
using TurnosEmer.Models;

namespace TurnosEmer.Servicios
{
    public interface IRepositorioMedicos
    {
        Task Actualizar(Medico medico);
        Task Borrar(int id);
        Task Crear(Medico medico);
        Task<IEnumerable<Medico>> Obtener();
        Task<int> ObtenerIdMedico(string id);
        Task<Medico> ObtenerPorId(int id);
    }

    public class RepositorioMedicos: IRepositorioMedicos
    {
        private readonly string connectionString;
        public RepositorioMedicos(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }


        //Metodo para crear un Medico
        public async Task Crear(Medico medico)
        {
            using var connection = new SqlConnection(connectionString);
            var id = await connection.QuerySingleAsync<int>(@"INSERT INTO Medicos (Nombre,Apellido,Dni,Especialidad,Estado)
                                                            VALUES (@Nombre,@Apellido,@Dni,@Especialidad,@Estado);
                                                            SELECT SCOPE_IDENTITY();", medico);
            medico.Id = id;
        }

        //lISTAR MEDICOS
        public async Task<IEnumerable<Medico>> Obtener()
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryAsync<Medico>(@"SELECT * FROM Medicos WHERE Estado = 1 ");
        }

        //EDITAR

        public async Task<Medico> ObtenerPorId(int id)
        {
            using var connection = new SqlConnection(connectionString);
            return await connection.QueryFirstOrDefaultAsync<Medico>("SELECT * FROM Medicos WHERE Id = @Id ", new {id});
        }


        //public async Task<Medico> ObtenerIdMedico(string id)
        //{
        //    using var connection = new SqlConnection(connectionString);

        //    return await connection.QueryFirstOrDefaultAsync<Medico>(@"SELECT * 
        //                                                           FROM Medicos 
        //                                                           WHERE UsuarioLoginId = @id", new { id });
        //}

        public async Task<int> ObtenerIdMedico(string id)
        {
            using var connection = new SqlConnection(connectionString);

            return await connection.QueryFirstOrDefaultAsync<int>(@"SELECT Id 
                                                                   FROM Medicos 
                                                                   WHERE UsuarioLoginId = @id", new { id });
        }




        //ACTUALIZAR
        public async Task Actualizar(Medico medico)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE Medicos SET Nombre=@Nombre, Apellido=@Apellido, Dni = @Dni,Especialidad = @Especialidad WHERE Id = @Id", medico);
        }

        //BORRAR

        public async Task Borrar(int id)
        {
            using var connection = new SqlConnection(connectionString);
            //await connection.ExecuteAsync(@"DELETE Medicos WHERE Id = @Id", new { id });
            await connection.ExecuteAsync("UPDATE Medicos SET Estado = 0 WHERE Id=@Id", new { id });
        }
    }
}
