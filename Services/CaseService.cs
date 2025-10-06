using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Services.Abstractions;
using Shared.CaseDtos;
using Shared.ClientDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CaseService
        (IUnitOfWork unitOfWork,
        IMapper mapper,
        IMessageService messageService,
        ICaseRepository caseRepository
        ) : ICaseService
    {
        public async Task<ServiceResult> CreateCaseAsync(CaseDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Title))
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));

            var isExists = await caseRepository.GetAsync(c => c.Title == request.Title && c.IsDeleted == false);

            if (isExists != null)
                return ServiceResult.Failure(messageService.GetMessage("CaseExists"));

            var Case = mapper.Map<Case>(request);
            await caseRepository.AddAsync(Case);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("RegisterSuccessfully"));
        }

        public async Task<ServiceResult> DeleteCaseAsync(int caseId)
        {
            if(caseId != 0)
            {
                var Case = await caseRepository.GetAsync(ic => ic.Id == caseId && ic.IsDeleted == false);

                if (Case != null)
                {
                    Case.IsDeleted = true;
                    caseRepository.Update(Case);
                    await unitOfWork.SaveChangesAsync();

                    return ServiceResult.Success(messageService.GetMessage("DeleteSuccessfully"));
                }

            }
           return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
        }

        public async Task<PaginatedResult<CaseDto>> GetAllCasesAsync(int pageIndex)
        {
            var query = caseRepository.GetAll()
                 .Where(c => c.IsDeleted == false)
                 //.OrderBy(c => c.Id)
                 .ProjectTo<CaseDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(query, pageIndex);
        }

        public async Task<CaseDto> GetCasesByIdAsync(int caseId)
        {
            var Case = await caseRepository.GetAsync(c => c.Id == caseId && c.IsDeleted == false);

            if (Case != null)
            {
                var CaseRes = mapper.Map<CaseDto>(Case);
                return CaseRes;
            }
            return null;
        }

        public async Task<ServiceResult> RestoreCaseAsync(int caseId)
        {
            if (caseId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            var Case = await caseRepository.GetAsync(c => c.Id == caseId && c.IsDeleted == true);

            if (Case == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            Case.IsDeleted = false;
            caseRepository.Update(Case);

            await unitOfWork.SaveChangesAsync();
            return ServiceResult.Success(messageService.GetMessage("RestoreSuccessfully"));

        }

        public async Task<ServiceResult> UpdateCaseAsync(int caseId, CaseDto request)
        {
            if (caseId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            if (request == null || string.IsNullOrWhiteSpace(request.Title))
            {
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));
            }

            var Case = await caseRepository.GetAsync(c => c.Id == caseId && c.IsDeleted == true);

            if (Case == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            mapper.Map(request, Case);
            caseRepository.Update(Case);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("UpdateSuccessfully"));

        }
    }
}
