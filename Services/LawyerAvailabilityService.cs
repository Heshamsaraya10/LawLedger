using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Services.Abstractions;
using Shared.LawyerDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class LawyerAvailabilityService(IUnitOfWork unitOfWork,
        IMapper mapper,
        IMessageService messageService,
        ILawyerAvailabilityRepository availabilityRepository
        ) : ILawyerAvailabilityService
    {
        public async Task<ServiceResult> AddAvailabilityAsync(LawyerAvailabilityDto request)
        {
            if (request == null || request.LawyerId == 0)
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));

            var availability = mapper.Map<LawyerAvailability>(request);
            await availabilityRepository.AddAsync(availability);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("UpdateSuccessfully"));
        }

        public async Task<ServiceResult> DeleteAvailabilityAsync(int id)
        {
            var availability = await availabilityRepository.GetByIdAsync(id);
            if (availability == null || availability.IsDeleted)
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));

            availability.IsDeleted = true;
            availabilityRepository.Update(availability);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("DeleteSuccessfully"));
        }

        public async Task<PaginatedResult<LawyerAvailabilityDto>> GetAllAvailabilitiesAsync(int pageIndex)
        {
            var query = availabilityRepository.GetAll()
                  .Where(a => !a.IsDeleted)
                  .OrderBy(a => a.DayOfWeek)
                  .ProjectTo<LawyerAvailabilityDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(query, pageIndex);
        }

        public async Task<IEnumerable<LawyerAvailabilityDto>> GetAvailabilityByLawyerAsync(int lawyerId)
        {
            var availabilitys = await availabilityRepository.GetAll()
                      .Where(a => a.LawyerId == lawyerId && !a.IsDeleted)
                      .ToListAsync();

            return mapper.Map<IEnumerable<LawyerAvailabilityDto>>(availabilitys);
        }

        public async Task<ServiceResult> UpdateAvailabilityAsync(int id, LawyerAvailabilityDto request)
        {
            var existing = await availabilityRepository.GetByIdAsync(id);
            if (existing == null || existing.IsDeleted)
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));

            mapper.Map(request, existing);
            availabilityRepository.Update(existing);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("UpdateSuccessfully"));
        }
    }
}
