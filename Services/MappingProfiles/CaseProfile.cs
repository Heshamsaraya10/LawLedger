using AutoMapper;
using Domain.Entities;
using Shared.CaseDtos;
using Shared.ClientDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class CaseProfile : Profile
    {
        public CaseProfile()
        {
            CreateMap<Case, CaseDto>()
            .ForMember(d => d.LawyerName,
             opt => opt.MapFrom(src => src.Lawyer != null ? src.Lawyer.NameArabic : string.Empty))
           .ForMember(d => d.CourtName,
             opt => opt.MapFrom(src => src.Court != null ? src.Court.NameArabic : string.Empty)).ReverseMap();

            CreateMap<CaseDto, Case>()
            .ForMember(d => d.IsDeleted, obj => obj.MapFrom(src => false));
        }
    }
}
