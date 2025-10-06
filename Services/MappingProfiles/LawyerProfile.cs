using AutoMapper;
using Domain.Entities;
using Shared.ClientDtos;
using Shared.LawyerDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class LawyerProfile : Profile
    {
        public LawyerProfile()
        {
            CreateMap<Lawyer, LawyerDto>()
                .ForMember(d => d.CasesName,
             opt => opt.MapFrom(src => src.Cases.FirstOrDefault().Title)).ReverseMap();

            CreateMap<LawyerDto, Lawyer>()
                 .ForMember(d => d.IsDeleted, obj => obj.MapFrom(src => false));

            CreateMap<Lawyer, LawyerWithCasesDto>()
                   .ForMember(d => d.Cases,
                       opt => opt.MapFrom(src => src.Cases))
                   .ReverseMap();

            CreateMap<LawyerRating, LawyerRatingDto>().ReverseMap();
        }
    }
}
