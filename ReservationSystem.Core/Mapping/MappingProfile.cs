using AutoMapper;
using ReservationSystem.Core.DTOs;
using ReservationSystem.Core.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ReservationSystem.Core.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Reservation, ReservationDto>()
               .ForMember(d => d.ResourceName, opt => opt.MapFrom(s => s.Resource.Name))
               .ForMember(d => d.ResourceType, opt => opt.MapFrom(s => s.Resource.Type.Name))
               .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.User.UserName));

            CreateMap<Reservation, ReservationReportDto>()
                .ForMember(d => d.ResourceName, opt => opt.MapFrom(s => s.Resource.Name))
                .ForMember(d => d.ResourceType, opt => opt.MapFrom(s => s.Resource.Type.Name))
                .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.User.UserName));

            CreateMap<Resource, ResourceDto>().ForMember(dest => dest.ResourceTypeName,opt => opt.MapFrom(src => src.Type.Name));

            CreateMap<CreateResourceDto, Resource>();

        }
    }
}
