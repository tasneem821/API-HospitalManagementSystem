using API_HospitalManagementSystem.Contexts;
using API_HospitalManagementSystem.Entities;
using API_HospitalManagementSystem.Reposatiries.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API_HospitalManagementSystem.Reposatiries.Classes
{
    public class DoctorRepository:GenericReposatiry<Doctor>,IDoctorRepository
    {
        public DoctorRepository(ClinicDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
            => await _Set.AsNoTracking()
                          .Include(d => d.Clinic)
                          .ToListAsync(ct);

        public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
            => await _Set.AsNoTracking()
                          .Include(d => d.Clinic)
                          .FirstOrDefaultAsync(d => d.Id == id, ct);
    }
}
