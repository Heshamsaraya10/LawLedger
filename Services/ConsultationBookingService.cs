using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Services.Abstractions;
using Shared.BookingDtos;
using Shared.Enums;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ConsultationBookingService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IMessageService messageService,
        IConsultationBookingRepository consultationBookingRepository,
        ILawyerAvailabilityRepository availabilityRepository
        ) : IConsultationBookingService
    {
        public async Task<ServiceResult> CreateBookingAsync(ConsultationBookingDto request)
        {
            if (request == null || request.ClientId == 0 || request.LawyerId == 0)
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));
            var scheduledLocal = request.ScheduledAt.ToLocalTime();
            var dayOfWeek = request.ScheduledAt.DayOfWeek;
            var timeOfDay = request.ScheduledAt.TimeOfDay;

            var availability = await availabilityRepository
                .AsQueryable(
                la => la.LawyerId == request.LawyerId &&
                    la.DayOfWeek == dayOfWeek &&
                    la.StartTime <= timeOfDay &&
                    la.EndTime >= timeOfDay.Add(TimeSpan.FromMinutes(request.DurationMinutes)) &&
                    !la.IsDeleted
                ).FirstOrDefaultAsync();

            if (availability == null)
                return ServiceResult.Failure(messageService.GetMessage("LawyerNotAvailable"));

            var overlappingBooking = await consultationBookingRepository
                .AsQueryable(
                    b => b.LawyerId == request.LawyerId &&
                    b.Status != BookingStatus.Cancelled &&
                    b.ScheduledAt < request.ScheduledAt.AddMinutes(request.DurationMinutes) &&
                     b.ScheduledAt.AddMinutes(b.DurationMinutes) > request.ScheduledAt
                ).AnyAsync();

            if (overlappingBooking)
                return ServiceResult.Failure(messageService.GetMessage("TimeSlotTaken"));

            var booking = mapper.Map<ConsultationBooking>(request);

            
            await consultationBookingRepository.AddAsync(booking);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("BookingCreated"));
        }

        public async Task<PaginatedResult<ConsultationBookingDto>> GetAllBookingsAsync(int pageIndex)
        {
            var query = consultationBookingRepository.GetAll()
              .Where(b => !b.IsDeleted)
              .Include(b => b.Client)
              .Include(b => b.Lawyer)
              .OrderByDescending(b => b.ScheduledAt)
              .ProjectTo<ConsultationBookingDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(query, pageIndex);
        }

        public async Task<ConsultationBookingDto> GetBookingByIdAsync(int bookingId)
        {
            var booking = await consultationBookingRepository.GetAll()
                              .Include(b => b.Client)
                              .Include(b => b.Lawyer)
                              .FirstOrDefaultAsync(b => b.Id == bookingId);

            return booking == null ? null : mapper.Map<ConsultationBookingDto>(booking);
        }

        public async Task<IEnumerable<ConsultationBookingDto>> GetBookingsByClientAsync(int clientId)
        {
            var bookings = await consultationBookingRepository.GetAll()
                 .Where(b => b.ClientId == clientId && !b.IsDeleted)
                 .Include(b => b.Lawyer)
                 .ToListAsync();

            return mapper.Map<IEnumerable<ConsultationBookingDto>>(bookings);
        }

        public async Task<IEnumerable<ConsultationBookingDto>> GetBookingsByLawyerAsync(int lawyerId)
        {
            var bookings = await consultationBookingRepository.GetAll()
                             .Where(b => b.LawyerId == lawyerId && !b.IsDeleted)
                             .Include(b => b.Client)
                             .ToListAsync();

            return mapper.Map<IEnumerable<ConsultationBookingDto>>(bookings);
        }

        public async Task<ServiceResult> UpdateBookingStatusAsync(int bookingId, BookingStatus status)
        {
            var now = DateTime.UtcNow;

            var toComplete = await consultationBookingRepository.GetAll()
                       .Where(b => b.Status == BookingStatus.Confirmed &&
                                   b.ScheduledAt.AddMinutes(b.DurationMinutes) <= now &&
                                   !b.IsDeleted)
                       .ToListAsync();

            foreach (var booking in toComplete)
            {
                booking.Status = BookingStatus.Completed;
                consultationBookingRepository.Update(booking);
            }

            var toExpire = await consultationBookingRepository.GetAll()
                       .Where(b => b.Status == BookingStatus.Pending &&
                                   b.ScheduledAt <= now &&
                                   !b.IsDeleted)
                       .ToListAsync();

            foreach (var booking in toExpire)
            {
                booking.Status = BookingStatus.Expired;
                consultationBookingRepository.Update(booking);
            }
            await unitOfWork.SaveChangesAsync();
            return ServiceResult.Success("Booking status updated successfully");
        }

    }
}
