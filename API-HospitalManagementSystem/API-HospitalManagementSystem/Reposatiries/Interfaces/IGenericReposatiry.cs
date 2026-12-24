using API_HospitalManagementSystem.Entities;

namespace API_HospitalManagementSystem.Reposatiries.Interfaces
{
    public interface IGenericReposatiry<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id , CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(TEntity entity, CancellationToken ct = default);

        Task<int> DeleteAsync(TEntity entity , CancellationToken ct = default);

    }
}
