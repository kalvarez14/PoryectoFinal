namespace Final.Services
{
    public class RoleService : IRoleService
    {
        public UserRole CurrentRole { get; set; } = UserRole.Estudiante; // default
        public int? CurrentEstudianteId { get; set; }
    }
}