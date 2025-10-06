using AutoMapper;
using Domain.Entities;
using Shared.ClientDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class ClientProfile : Profile
    {
        public ClientProfile()
        {
            CreateMap<Client, ClientDto>()
                .ForMember(d => d.CaseName,
                    opt => opt.MapFrom(src => src.Cases.FirstOrDefault().Title)).ReverseMap();

            CreateMap<ClientDto, Client>()
                .ForMember(d => d.IsDeleted, obj => obj.MapFrom(src => false));

            CreateMap<Client, ClientWithCasesDto>()
                 .ForMember(d => d.Cases,
                     opt => opt.MapFrom(src => src.Cases))
                 .ReverseMap();
                

        }
    }
}
