using Microsoft.EntityFrameworkCore;
using Final.Data;
using Final.Models;

namespace Final.Repositories
{
    public class MateriaRepository : IRepository<Materia>
    {
        private readonly ApplicationDbContext _db;

        public MateriaRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Materia entity)
        {
            _db.Materias.Add(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var m = await _db.Materias.FindAsync(id);
            if (m != null)
            {
                _db.Materias.Remove(m);
                await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Materia>> GetAllAsync()
        {
            return await _db.Materias.AsNoTracking().ToListAsync();
        }

        public async Task<Materia?> GetByIdAsync(int id)
        {
            return await _db.Materias.AsNoTracking().FirstOrDefaultAsync(x => x.IdMateria == id);
        }

        public async Task UpdateAsync(Materia entity)
        {
            var local = _db.Set<Materia>().Local.FirstOrDefault(e => e.IdMateria == entity.IdMateria);
            if (local != null)
            {
                _db.Entry(local).CurrentValues.SetValues(entity);
            }
            else
            {
                _db.Materias.Attach(entity);
                _db.Entry(entity).State = EntityState.Modified;
            }

            await _db.SaveChangesAsync();
        }
    }
}
