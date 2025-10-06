using Shared.LawyerDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface ILawyerAvailabilityService
    {
        Task<ServiceResult> AddAvailabilityAsync(LawyerAvailabilityDto request);
        Task<ServiceResult> UpdateAvailabilityAsync(int id, LawyerAvailabilityDto request);
        Task<ServiceResult> DeleteAvailabilityAsync(int id);
        Task<IEnumerable<LawyerAvailabilityDto>> GetAvailabilityByLawyerAsync(int lawyerId);
        Task<PaginatedResult<LawyerAvailabilityDto>> GetAllAvailabilitiesAsync(int pageIndex);
    }
}
