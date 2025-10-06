using AutoMapper;
using Domain.Entities;
using Shared.CourtDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class CourtProfile : Profile
    {
        public CourtProfile()
        {
            CreateMap<Court, CourtDto>().ReverseMap()
            .ForMember(d => d.IsDeleted, obj => obj.MapFrom(src => false)); 

        }
    }
}
