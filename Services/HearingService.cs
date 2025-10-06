using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Contracts;
using Domain.Entities;
using Services.Abstractions;
using Shared.CourtDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class HearingService(IUnitOfWork unitOfWork,
        IMapper mapper,
        IMessageService messageService,
        IHearingRepository hearingRepository
        ) : IHearingService
    {
        public async Task<ServiceResult> CreateHearingAsync(HearingDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.JudgeNameAr))
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));

            var isExists = await hearingRepository.GetAsync(c => c.JudgeNameAr == request.JudgeNameAr && c.IsDeleted == false);
            if (isExists != null)
                return ServiceResult.Failure(messageService.GetMessage("HearingExists"));

            var hearing = mapper.Map<Hearing>(request);
            await hearingRepository.AddAsync(hearing);
            await unitOfWork.SaveChangesAsync(); 

            return ServiceResult.Success(messageService.GetMessage("RegisterSuccessfully"));
        }
         
        public async Task<ServiceResult> DeleteHearingAsync(int hearingId)
        {
            if (hearingId != 0)
            {
                var Hearing = await hearingRepository.GetAsync(ic => ic.Id == hearingId && ic.IsDeleted == false);

                if (Hearing != null)
                {
                    Hearing.IsDeleted = true;
                    hearingRepository.Update(Hearing);
                    await unitOfWork.SaveChangesAsync();
                }
            }
            return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
        }

        public async Task<PaginatedResult<HearingDto>> GetAllHearingsAsync(int pageIndex)
        {
            var query = hearingRepository.GetAll()
                .Where(c => c.IsDeleted == false)
                .OrderBy(c => c.Id)
                .ProjectTo<HearingDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(query, pageIndex);
        }

        public async Task<HearingDto> GetHearingByIdAsync(int hearingId)
        {
            var Hearing = await hearingRepository.GetAsync(ic => ic.Id == hearingId && ic.IsDeleted == false);

            if (Hearing != null)
            {
                var HearingRes = mapper.Map<HearingDto>(Hearing);
                return HearingRes;
            }
            return null;
        }


        public async Task<ServiceResult> RestoreHearingAsync(int hearingId)
        {
            if (hearingId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            var hearing = await hearingRepository.GetAsync(c => c.Id == hearingId && c.IsDeleted == true);

            if (hearing == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            hearing.IsDeleted = false;
            hearingRepository.Update(hearing);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("RestoreSuccessfully"));
        }

        public async Task<ServiceResult> UpdateHearingAsync(int hearingId, HearingDto request)
        {
            if (hearingId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            var Hearing = await hearingRepository.GetAsync(ic => ic.Id == hearingId && ic.IsDeleted == false);

            if (Hearing == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            mapper.Map(request, Hearing);
            hearingRepository.Update(Hearing);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("UpdateSuccessfully"));
        }
    }
}
