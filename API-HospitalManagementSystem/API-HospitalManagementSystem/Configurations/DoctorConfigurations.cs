using API_HospitalManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API_HospitalManagementSystem.Configurations
{
    public class DoctorConfigurations:IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.FullName).IsRequired().HasMaxLength(150);
            builder.Property(d => d.Email).IsRequired().HasMaxLength(150);
            builder.HasIndex(d => d.Email).IsUnique();
            builder.Property(d => d.Phone).IsRequired().HasMaxLength(20);
            builder.Property(d => d.Title).IsRequired().HasConversion<string>().HasMaxLength(50);
            builder.Property(d => d.YearsOfExperience).IsRequired();

            builder.HasOne(d => d.Clinic)
                   .WithMany()
                   .HasForeignKey(d => d.ClinicId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
