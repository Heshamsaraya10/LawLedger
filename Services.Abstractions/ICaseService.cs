using Shared.CaseDtos;
using Shared.ClientDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface ICaseService
    {
        Task<ServiceResult> CreateCaseAsync(CaseDto request);
        Task<PaginatedResult<CaseDto>> GetAllCasesAsync(int pageIndex);
        Task<CaseDto> GetCasesByIdAsync(int caseId);
        Task<ServiceResult> UpdateCaseAsync(int caseId, CaseDto request);
        Task<ServiceResult> DeleteCaseAsync(int caseId);
        Task<ServiceResult> RestoreCaseAsync(int caseId);
    }
}
