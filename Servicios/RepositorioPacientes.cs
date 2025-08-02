using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Identity.Client;
using TurnosEmer.Models;

namespace TurnosEmer.Servicios
{
    //Interfaz
    public interface IRepositorioPacientes
    {
        Task Actualizar(Paciente paciente);
        Task Borrar(int id);
        Task<int> ContarPacientes();
        Task Crear(Paciente paciente);
        Task<bool> Existe(int dni, int id = 0);
        Task<IEnumerable<Paciente>> Obtener();
        Task<IEnumerable<Paciente>> ObtenerPaginado(PaginacionViewModel paginacion);
        Task<Paciente> ObtenerPorId(int id);
    }

    
    public class RepositorioPacientes: IRepositorioPacientes
    {
        private readonly string connectionString;

        //constructor
        public RepositorioPacientes(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }


        //Metodos de la Clase
        //Alta Paciente
        public async Task Crear(Paciente paciente)
        {
            using var connection = new SqlConnection(connectionString);
            //var id = await connection.QuerySingleAsync<int>($@"INSERT INTO Pacientes (Nombre,Apellido,Dni,NumeroAfiliado,ObraSocial,Telefono,Direccion,AfiliadoConvenio)
            //                                    VALUES (@Nombre,@Apellido,@Dni,@NumeroAfiliado,@ObraSocial,@Telefono,@Direccion,@AfiliadoConvenio);
            //                                    SELECT SCOPE_IDENTITY();", paciente);

            var id = await connection.QuerySingleAsync<int>($@"INSERT INTO Pacientes (Nombre,Apellido,Dni,NumeroAfiliado,ObraSocial,Telefono,Direccion,AfiliadoConvenio,Estado)
                                                VALUES (@Nombre,@Apellido,@Dni,@NumeroAfiliado,@ObraSocial,@Telefono,@Direccion,@AfiliadoConvenio,@Estado);
                                                SELECT SCOPE_IDENTITY();", paciente);
            paciente.Id = id;
        }

        //Verifica si Existe segun dni
        //El Parametro id es para el caso de la EDICION, editar un paciente cargado
        public async Task<bool> Existe(int dni, int id = 0)
        {
            using var connetion = new SqlConnection(connectionString);
            var existe = await connetion.QueryFirstOrDefaultAsync<int>(@"SELECT 1
                                                                        FROM Pacientes
                                                                        WHERE Dni = @Dni AND Id <> @id;",
                                                                        new { dni, id });       
            return existe == 1;
        }

        //Listado de Pacientes
        public async Task<IEnumerable<Paciente>> Obtener()
        {
            using var connection = new SqlConnection(connectionString);
            //return await connection.QueryAsync<Paciente>(@"SELECT Id,Nombre,Apellido,Dni,NumeroAfiliado,ObraSocial,Telefono,Direccion,AfiliadoConvenio
            //                                                FROM Pacientes");
            return await connection.QueryAsync<Paciente>(@"SELECT Id,Nombre,Apellido,Dni,NumeroAfiliado,ObraSocial,Telefono,Direccion,AfiliadoConvenio
                                                            FROM Pacientes WHERE Estado = 1");

        }

        //Listado de Pacientes Paginados
        public async Task<IEnumerable<Paciente>> ObtenerPaginado(PaginacionViewModel paginacion)
        {
            using var connection = new SqlConnection(connectionString);
            
            return await connection.QueryAsync<Paciente>(@$"SELECT Id,Nombre,Apellido,Dni,NumeroAfiliado,ObraSocial,Telefono,Direccion,AfiliadoConvenio
                                                            FROM Pacientes 
                                                            WHERE Estado = 1
                                                            ORDER BY Nombre,Apellido        
                                                            OFFSET {paginacion.RecordsASaltar} ROWS FETCH NEXT {paginacion.RecordsPorPagina}
                                                            ROWS ONLY");
        }

        public async Task<int> ContarPacientes()
        {
            using var connection = new SqlConnection(connectionString);
          
            return await connection.ExecuteScalarAsync<int>(@"SELECT COUNT(*)
                                                                    FROM Pacientes WHERE Estado = 1");
        }

        //Editar un paciente
        public async Task Actualizar(Paciente paciente)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.ExecuteAsync(@"UPDATE Pacientes
                                            SET	Nombre = @Nombre, Apellido=@Apellido,Dni=@Dni, NumeroAfiliado=@NumeroAfiliado, ObraSocial=@ObraSocial,Telefono=@Telefono,Direccion=@Direccion,AfiliadoConvenio=@AfiliadoConvenio
                                            WHERE Id = @Id;", paciente);
        }

        //Obtener un Paciente por su ID
        public async Task<Paciente> ObtenerPorId(int id)
        {
            using var connection = new SqlConnection(connectionString);
            //return await connection.QueryFirstOrDefaultAsync<Paciente>(@"SELECT Id,Nombre,Apellido,Dni,NumeroAfiliado,ObraSocial,Telefono,Direccion,AfiliadoConvenio
            //                                                            FROM Pacientes
            //                                                            WHERE Id = @Id",
            //                                                            new { id });
            return await connection.QueryFirstOrDefaultAsync<Paciente>(@"SELECT Id,Nombre,Apellido,Dni,NumeroAfiliado,ObraSocial,Telefono,Direccion,AfiliadoConvenio
                                                                        FROM Pacientes
                                                                        WHERE Id = @Id and Estado = 1",
                                                                       new { id });
        }    

        //Borrar Paciente por su ID
        public async Task Borrar(int id)
        {
            using var connection = new SqlConnection(connectionString);
            // await connection.ExecuteAsync("DELETE Pacientes WHERE Id=@Id", new { id });
            await connection.ExecuteAsync("UPDATE Pacientes SET Estado = 0 WHERE Id=@Id", new { id });
        }
    }
}
