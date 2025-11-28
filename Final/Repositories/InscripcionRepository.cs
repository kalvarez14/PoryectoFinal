using Microsoft.EntityFrameworkCore;
using Final.Data;
using Final.Models;

namespace Final.Repositories
{
    public class InscripcionRepository : IInscripcionRepository
    {
        private readonly ApplicationDbContext _db;

        public InscripcionRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Inscripcion entity)
        {
            _db.Inscripciones.Add(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var i = await _db.Inscripciones.FindAsync(id);
            if (i != null)
            {
                _db.Inscripciones.Remove(i);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Inscripcion>> GetAllAsync()
        {
            // include related student and materia for listing
            return await _db.Inscripciones.Include(i => i.Estudiante).Include(i => i.Materia).AsNoTracking().ToListAsync();
        }

        public async Task<Inscripcion?> GetByIdAsync(int id)
        {
            return await _db.Inscripciones.Include(i => i.Estudiante).Include(i => i.Materia).AsNoTracking().FirstOrDefaultAsync(x => x.IdInscripcion == id);
        }

        public async Task UpdateAsync(Inscripcion entity)
        {
            var local = _db.Set<Inscripcion>().Local.FirstOrDefault(e => e.IdInscripcion == entity.IdInscripcion);
            if (local != null)
            {
                _db.Entry(local).CurrentValues.SetValues(entity);
            }
            else
            {
                _db.Inscripciones.Attach(entity);
                _db.Entry(entity).State = EntityState.Modified;
            }

            await _db.SaveChangesAsync();
        }

        public async Task<bool> DuplicateExistsAsync(int idEstudiante, int idMateria, string periodo, int? ignoreId = null)
        {
            return await _db.Inscripciones.AnyAsync(i => i.IdEstudiante == idEstudiante && i.IdMateria == idMateria && i.Periodo == periodo && (!ignoreId.HasValue || i.IdInscripcion != ignoreId.Value));
        }
    }
}
