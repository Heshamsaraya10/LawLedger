using AutoMapper;
using Domain.Entities;
using Shared.BookingDtos;
using Shared.LawyerDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class LawyerAvailabilityProfile : Profile
    {
        public LawyerAvailabilityProfile()
        {
            CreateMap<LawyerAvailability, LawyerAvailabilityDto>()
             .ForMember(L => L.LawyerId, opt => opt.MapFrom(src => src.LawyerId))
             .ForMember(L => L.DayOfWeek, opt => opt.MapFrom(src => src.DayOfWeek))
             .ForMember(L => L.StartTime, opt => opt.MapFrom(src => src.StartTime))
             .ForMember(L => L.EndTime, opt => opt.MapFrom(src => src.EndTime))
             .ReverseMap();


            CreateMap<LawyerAvailabilityDto, LawyerAvailability>()
                .ForMember(c => c.IsDeleted, opt => opt.MapFrom(src => false));
        }
    }
}
