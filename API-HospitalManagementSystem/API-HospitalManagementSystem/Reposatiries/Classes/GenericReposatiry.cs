using API_HospitalManagementSystem.Contexts;
using API_HospitalManagementSystem.Entities;
using API_HospitalManagementSystem.Reposatiries.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_HospitalManagementSystem.Reposatiries.Classes
{
    public class GenericReposatiry<TEntity> : IGenericReposatiry<TEntity> where TEntity : BaseEntity
    {
        protected readonly ClinicDbContext dbContext;
        protected readonly DbSet<TEntity> _Set;

        public GenericReposatiry(ClinicDbContext dbContext)
                {
            this.dbContext = dbContext;
            _Set = dbContext.Set<TEntity>();
        }
        public async  Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Add(entity);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Remove(entity);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
=> await _Set.AsNoTracking().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
=> await _Set.FindAsync([id], ct);

        public async Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Update(entity);
            return await dbContext.SaveChangesAsync(ct);
        }
    }
}
