using System.Threading.Tasks;
using System.Collections.Generic;

namespace Final.Repositories
{
    public interface IEstudianteRepository : IRepository<Final.Models.Estudiante>
    {
        Task<bool> MatriculaExistsAsync(string matricula, int? ignoreId = null);
        Task<bool> CorreoExistsAsync(string correo, int? ignoreId = null);
        Task<Final.Models.Estudiante?> GetByMatriculaAsync(string matricula);
    }
}
