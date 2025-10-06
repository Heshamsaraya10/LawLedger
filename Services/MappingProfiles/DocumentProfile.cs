using AutoMapper;
using Domain.Entities;
using Shared.ClientDtos;
using Shared.DocumentDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class DocumentProfile : Profile
    {
        public DocumentProfile()
        {
            CreateMap<Document, DocumentDto>()
            //.ForMember(d => d.CaseName, opt => opt.MapFrom(src => src.Case.Title))
             //.ForMember(d => d.CaseDescription, opt => opt.MapFrom(src => src.Case.Description))

            .ReverseMap().ForMember(d => d.IsDeleted, obj => obj.MapFrom(src => false)); ;
        }
    }
}
