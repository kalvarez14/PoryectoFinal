namespace Final.Services
{
    public enum UserRole
    {
        Estudiante,
        Docente,
        Administrativo
    }

    public interface IRoleService
    {
        UserRole CurrentRole { get; set; }
        // Id of the logged-in student (when role is Estudiante)
        int? CurrentEstudianteId { get; set; }
    }
}