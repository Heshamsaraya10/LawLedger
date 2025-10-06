using Shared.CourtDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IHearingService
    {
        Task<ServiceResult> CreateHearingAsync(HearingDto request);
        Task<PaginatedResult<HearingDto>> GetAllHearingsAsync(int pageIndex);
        Task<HearingDto> GetHearingByIdAsync(int hearingId);
        Task<ServiceResult> UpdateHearingAsync(int hearingId, HearingDto request);
        Task<ServiceResult> DeleteHearingAsync(int hearingId);

        Task<ServiceResult> RestoreHearingAsync(int hearingId);
    }
}
