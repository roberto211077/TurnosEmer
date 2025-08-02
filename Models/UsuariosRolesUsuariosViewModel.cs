namespace TurnosEmer.Models
{
    public class UsuariosRolesUsuariosViewModel
    {
        public required string UsuarioId { get; set; }
        public required string Nombre { get; set; }
        public IEnumerable<UsuarioRolViewModel> Roles { get; set; }
    }
}
