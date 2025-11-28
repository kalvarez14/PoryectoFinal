using Microsoft.EntityFrameworkCore;
using Final.Data;
using Final.Models;

namespace Final.Repositories
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly ApplicationDbContext _db;

        public EstudianteRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Estudiante entity)
        {
            _db.Estudiantes.Add(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var e = await _db.Estudiantes.FindAsync(id);
            if (e != null)
            {
                _db.Estudiantes.Remove(e);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Estudiante>> GetAllAsync()
        {
            return await _db.Estudiantes.AsNoTracking().ToListAsync();
        }

        public async Task<Estudiante?> GetByIdAsync(int id)
        {
            return await _db.Estudiantes.AsNoTracking().FirstOrDefaultAsync(x => x.IdEstudiante == id);
        }

        public async Task<Estudiante?> GetByMatriculaAsync(string matricula)
        {
            return await _db.Estudiantes.AsNoTracking().FirstOrDefaultAsync(e => e.Matricula == matricula);
        }

        public async Task UpdateAsync(Estudiante entity)
        {
            // Avoid tracking conflicts: if an entity with the same key is already tracked, update its values instead
            var local = _db.Set<Estudiante>().Local.FirstOrDefault(e => e.IdEstudiante == entity.IdEstudiante);
            if (local != null)
            {
                // copy values into the tracked entity
                _db.Entry(local).CurrentValues.SetValues(entity);
            }
            else
            {
                // attach and mark as modified
                _db.Estudiantes.Attach(entity);
                _db.Entry(entity).State = EntityState.Modified;
            }

            await _db.SaveChangesAsync();
        }

        public async Task<bool> MatriculaExistsAsync(string matricula, int? ignoreId = null)
        {
            return await _db.Estudiantes.AnyAsync(e => e.Matricula == matricula && (!ignoreId.HasValue || e.IdEstudiante != ignoreId.Value));
        }

        public async Task<bool> CorreoExistsAsync(string correo, int? ignoreId = null)
        {
            return await _db.Estudiantes.AnyAsync(e => e.Correo == correo && (!ignoreId.HasValue || e.IdEstudiante != ignoreId.Value));
        }
    }
}
