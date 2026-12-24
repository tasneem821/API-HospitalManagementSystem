using API_HospitalManagementSystem.Entities;

namespace API_HospitalManagementSystem.Reposatiries.Interfaces
{
    public interface IDoctorRepository:IGenericReposatiry<Doctor>
    {
        Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
        Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);
    }
}
