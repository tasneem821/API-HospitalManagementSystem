using API_HospitalManagementSystem.DTOS.clinics;

namespace API_HospitalManagementSystem.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDTO>> GetAllAsync(CancellationToken ct = default);
        Task<ClinicDTO?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<ClinicDTO> CreateAsync(CreateClinicDto entity, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id,UpdateClinicDto entity, CancellationToken ct = default);

        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
        Task<bool> ChangeStatusAsync(int id,UpdateClinicStatusDto entity, CancellationToken ct = default);
    }
}
