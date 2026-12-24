using API_HospitalManagementSystem.Entities.Enum;

namespace API_HospitalManagementSystem.Data_Seeding
{
    public class DoctorSeedDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }
        public string ClinicName { get; set; } = null!;
    }
}
