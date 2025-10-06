using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Services.Abstractions;
using Shared.CaseDtos;
using Shared.CourtDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CourtService(IUnitOfWork unitOfWork,
        IMapper mapper,
        IMessageService messageService,
        ICourtRepository courtRepository,
        IHearingRepository hearingRepository
        ) : ICourtService
    {
        public async Task<ServiceResult> CourtHasHearingsAsync(int courtId)
        {
            if (courtId == 0)
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));

            var court = await courtRepository.GetAsync(c => c.Id == courtId && !c.IsDeleted);
            if (court == null)
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));

            var hasHearings = await hearingRepository.GetAll()
                  .Include(h => h.Case) 
                  .AsNoTracking()
                  .AnyAsync(h => !h.IsDeleted && h.Case != null && h.Case.CourtId == courtId);

            return hasHearings
              ? ServiceResult.Success(messageService.GetMessage("HasHearings"))
              : ServiceResult.Failure(messageService.GetMessage("NoHearingsFound"));
        }

        public async Task<ServiceResult> CreateCourtAsync(CourtDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.NameArabic))
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));

            var isExists = await courtRepository.GetAsync(c => c.NameArabic == request.NameArabic && c.IsDeleted == false);
            if (isExists != null)
                return ServiceResult.Failure(messageService.GetMessage("CourtExists"));

            var court = mapper.Map <Court>(request);
            await courtRepository.AddAsync(court);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("RegisterSuccessfully"));
        }

        public async Task<ServiceResult> DeleteCourtAsync(int courtId)
        {
            if (courtId != 0)
            {
                var Court = await courtRepository.GetAsync(ic => ic.Id == courtId && ic.IsDeleted == false);

                if (Court != null)
                {
                    Court.IsDeleted=true;
                    courtRepository.Update(Court);
                    await unitOfWork.SaveChangesAsync();
                }
            }
            return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
        }

        public async Task<PaginatedResult<CourtDto>> GetAllCourtsAsync(int pageIndex)
        {
            var query = courtRepository.GetAll()
            .Where(c => c.IsDeleted == false)
            .OrderBy(c => c.Id)
            .ProjectTo<CourtDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(query, pageIndex);
        }

        public async Task<CourtDto> GetCourtByIdAsync(int courtId)
        {
            var Court = await courtRepository.GetAsync(ic => ic.Id == courtId && ic.IsDeleted == false);

            if (Court != null)
            {
                var CourtRes = mapper.Map<CourtDto>(Court);
                return CourtRes;
            }
            return null;
        }

        public async Task<PaginatedResult<CourtDto>> GetCourtsWithUpcomingHearingsAsync(DateTime fromDate, DateTime toDate, int pageIndex)
        {
            if (fromDate > toDate)
            {
                var tmp = fromDate;
                fromDate = toDate;
                toDate = tmp;
            }

            var courtIds = await hearingRepository.GetAll()
              .Include(h => h.Case)
              .Where(h => !h.IsDeleted &&
                          h.HearingDate >= fromDate &&
                          h.HearingDate <= toDate &&
                          h.Case != null &&
                          h.Case.CourtId != null)
              .Select(h => h.Case.CourtId)
              .Distinct()
              .ToListAsync();

            if (!courtIds.Any())
            {
                var empty = Enumerable.Empty<CourtDto>().AsQueryable();
                return await PaginationHelper.CreateAsync(empty, pageIndex);
            }

            var courtsQuery = courtRepository.GetAll()
               .Where(c => !c.IsDeleted && courtIds.Contains(c.Id))
               .OrderBy(c => c.NameEnglish) 
               .AsNoTracking()
               .ProjectTo<CourtDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(courtsQuery, pageIndex);
        }

        public async Task<PaginatedResult<HearingDto>> GetHearingsByCourtIdAsync(int courtId, int pageIndex =1)
        {
            if (courtId == 0)
            {
                var empty = Enumerable.Empty<HearingDto>().AsQueryable();
                return await PaginationHelper.CreateAsync(empty , pageIndex);
            }

            var query = hearingRepository.GetAll()
               .Where(h => !h.IsDeleted
                           && h.Case != null
                           && h.Case.CourtId == courtId)
               .OrderBy(h => h.HearingDate)
               .AsNoTracking()
               .ProjectTo<HearingDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(query, pageIndex);
        }

        public Task<PaginatedResult<CourtDto>> SearchCourtsAsync(string input, int pageIndex)
        {
            throw new NotImplementedException();
        }

        public async Task<ServiceResult> UpdateCourtAsync(int courtId, CourtDto request)
        {
            if (courtId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            var Court = await courtRepository.GetAsync(ic => ic.Id == courtId && ic.IsDeleted == false);

            if (Court == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            mapper.Map(request, Court);
            courtRepository.Update(Court);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("UpdateSuccessfully"));
        }
    }
}
