using AutoMapper;
using Domain.Entities;
using Shared.BookingDtos;
using Shared.CaseDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class ConsultationBookingProfile : Profile
    {
        public ConsultationBookingProfile()
        {
            CreateMap<ConsultationBooking, ConsultationBookingDto>()
                .ForMember(c => c.ClientId , opt => opt.MapFrom(src => src.ClientId))
                .ForMember(c => c.LawyerId, opt => opt.MapFrom(src => src.LawyerId))
                .ForMember(c => c.ScheduledAt, opt => opt.MapFrom(src => src.ScheduledAt))
                .ForMember(c => c.DurationMinutes, opt => opt.MapFrom(src => src.DurationMinutes))
                .ForMember(c => c.Notes, opt => opt.MapFrom(src => src.Notes))
                .ReverseMap();

            CreateMap<ConsultationBookingDto, ConsultationBooking>()
                .ForMember(c => c.IsDeleted, opt => opt.MapFrom(src => false));
        }
    }
}
