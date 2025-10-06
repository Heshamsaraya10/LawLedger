using Shared.CaseDtos;
using Shared.ClientDtos;
using Shared.CourtDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface ICourtService
    {
        Task<ServiceResult> CreateCourtAsync(CourtDto request);
        Task<PaginatedResult<CourtDto>> GetAllCourtsAsync(int pageIndex);
        Task<CourtDto> GetCourtByIdAsync(int courtId);
        Task<ServiceResult> UpdateCourtAsync(int courtId, CourtDto request);
        Task<ServiceResult> DeleteCourtAsync(int courtId);

        Task<PaginatedResult<CourtDto>> SearchCourtsAsync(string input, int pageIndex);

        Task<PaginatedResult<HearingDto>> GetHearingsByCourtIdAsync(int courtId , int pageIndex);

        Task<ServiceResult> CourtHasHearingsAsync(int courtId);

        Task<PaginatedResult<CourtDto>> GetCourtsWithUpcomingHearingsAsync(DateTime fromDate, DateTime toDate , int pageIndex);

    }
}
 