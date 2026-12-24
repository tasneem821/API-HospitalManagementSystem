using API_HospitalManagementSystem.DTOS.clinics;
using API_HospitalManagementSystem.Entities;
using API_HospitalManagementSystem.Reposatiries.Interfaces;
using API_HospitalManagementSystem.Services.Interfaces;
using AutoMapper;

namespace API_HospitalManagementSystem.Services.Classes
{
    public class ClinicService:IClinicService
    {
        private readonly IGenericReposatiry<Clinic> clinicReposatiry;
        private readonly IMapper mapper;

        public ClinicService(IGenericReposatiry<Clinic> ClinicReposatiry,IMapper mapper)
                {
            clinicReposatiry = ClinicReposatiry;
            this.mapper = mapper;
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto entity, CancellationToken ct = default)
        {
            var clinic = await clinicReposatiry.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            clinic.IsActive = entity.IsActive;
            var result = await clinicReposatiry.UpdateAsync(clinic, ct) > 0;
            return result;
        }

        public async Task<ClinicDTO> CreateAsync(CreateClinicDto entity, CancellationToken ct = default)
        {
            var clinic = mapper.Map<Clinic>(entity);
            await clinicReposatiry.AddAsync(clinic,ct);
            return mapper.Map<ClinicDTO>(clinic);

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
           var clinic = await clinicReposatiry.GetByIdAsync(id,ct);
            if (clinic is null) return false;
            var result = await clinicReposatiry.DeleteAsync(clinic, ct)>0;
            return result;

        }

        public async Task<IEnumerable<ClinicDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await clinicReposatiry.GetAllAsync(ct);
            return mapper.Map<IEnumerable<ClinicDTO>>(clinics);
        }

        public async Task<ClinicDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicReposatiry.GetByIdAsync(id, ct);
            return mapper.Map<ClinicDTO>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto entity, CancellationToken ct = default)
        {
            var clinic = await clinicReposatiry.GetByIdAsync(id, ct);
            if (clinic is null) return false;
            mapper.Map(entity, clinic);
            var result = await clinicReposatiry.UpdateAsync(clinic, ct) > 0;
            return result;
        }
    }
}
