using Shared.ClientDtos;
using Shared.LawyerDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface ILawyerService
    {
        Task<ServiceResult> CreateLawyerAsync(LawyerDto request);
        Task<PaginatedResult<LawyerDto>> GetAllLawyersAsync(int pageIndex);
        Task<LawyerDto> GetLawyersByIdAsync(int lawyerId);
        Task<ServiceResult> UpdateLawyersAsync(int lawyerId, LawyerDto request);
        Task<ServiceResult> DeleteLawyerAsync(int lawyerId);
        Task<ServiceResult> RestoreLawyerAsync(int lawyerId);
        Task<LawyerWithCasesDto> GetLawyerWithCasesAsync(int lawyerId);
        Task<PaginatedResult<LawyerDto>> SearchLawyersAsync(string input, int pageIndex);

        Task<ServiceResult> RateLawyerAsync(int lawyerId, int clientId, int score, string comment);
        Task<double> GetLawyerAverageRatingAsync(int lawyerId);
        Task<List<LawyerRatingDto>> GetLawyerRatingsAsync(int lawyerId);

    }
}
