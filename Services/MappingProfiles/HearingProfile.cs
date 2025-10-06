using AutoMapper;
using Domain.Entities;
using Shared.ClientDtos;
using Shared.CourtDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class HearingProfile : Profile
    {
        public HearingProfile()
        {
            CreateMap<Hearing, HearingDto>()
            .ForMember(h => h.CaseName ,
             opt => opt.MapFrom(src => src.Case.Title)).ReverseMap().ReverseMap();

            CreateMap<HearingDto, Hearing>()
            .ForMember(d => d.IsDeleted, obj => obj.MapFrom(src => false));
        }
    }
}
