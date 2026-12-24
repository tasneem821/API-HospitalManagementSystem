using API_HospitalManagementSystem.DTOS.Doctors;
using API_HospitalManagementSystem.Entities;
using API_HospitalManagementSystem.Reposatiries.Interfaces;
using API_HospitalManagementSystem.Services.Interfaces;
using AutoMapper;

namespace API_HospitalManagementSystem.Services.Classes
{
    public class DoctorService:IDoctorService
    {
        private readonly IDoctorRepository doctorRepository;
        private readonly IGenericReposatiry<Clinic> clinicRepository;
        private readonly IMapper mapper;

        public DoctorService(
            IDoctorRepository doctorRepository,
            IGenericReposatiry<Clinic> clinicRepository,
            IMapper mapper)
        {
            this.doctorRepository = doctorRepository;
            this.clinicRepository = clinicRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await doctorRepository.GetAllWithClinicAsync(ct);
            return mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
            return doctor is null ? null : mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(dto.ClinicId, ct);
            if (clinic is null) return null;

            var doctor = mapper.Map<Doctor>(dto);
            await doctorRepository.AddAsync(doctor, ct);

            doctor.Clinic = clinic;
            return mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            var clinicExists = await clinicRepository.GetByIdAsync(dto.ClinicId, ct);
            if (clinicExists is null) return false;

            mapper.Map(dto, doctor);
            return await doctorRepository.UpdateAsync(doctor, ct) > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null) return false;

            return await doctorRepository.DeleteAsync(doctor, ct) > 0;
        }
    }
}
