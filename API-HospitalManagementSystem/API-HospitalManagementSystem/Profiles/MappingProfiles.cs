using API_HospitalManagementSystem.DTOS.clinics;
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
                }
    }
}
