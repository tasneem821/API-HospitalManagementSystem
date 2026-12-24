using API_HospitalManagementSystem.DTOS.clinics;
using API_HospitalManagementSystem.DTOS.Doctors;
using API_HospitalManagementSystem.Entities;
using AutoMapper;

namespace API_HospitalManagementSystem.Profiles
{
    public class MappingProfiles:Profile
    {
        public MappingProfiles()
                {
            CreateMap<Clinic, ClinicDTO>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.ToString()))
                .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name));

            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }
    }
}
