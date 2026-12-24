using API_HospitalManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace API_HospitalManagementSystem.Contexts
{
    public class ClinicDbContext:DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext>options):base(options)
                {
                    
                }

        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
