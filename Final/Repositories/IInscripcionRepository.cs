using System.Threading.Tasks;
using System.Collections.Generic;

namespace Final.Repositories
{
    public interface IInscripcionRepository : IRepository<Final.Models.Inscripcion>
    {
        Task<bool> DuplicateExistsAsync(int idEstudiante, int idMateria, string periodo, int? ignoreId = null);
    }
}
