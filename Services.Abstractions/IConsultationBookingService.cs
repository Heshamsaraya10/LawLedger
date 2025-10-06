using Shared.BookingDtos;
using Shared.Enums;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IConsultationBookingService
    {
        Task<ServiceResult> CreateBookingAsync(ConsultationBookingDto request);
        Task<ServiceResult> UpdateBookingStatusAsync(int bookingId, BookingStatus status);
        Task<PaginatedResult<ConsultationBookingDto>> GetAllBookingsAsync(int pageIndex);
        Task<ConsultationBookingDto> GetBookingByIdAsync(int bookingId);
        Task<IEnumerable<ConsultationBookingDto>> GetBookingsByClientAsync(int clientId);
        Task<IEnumerable<ConsultationBookingDto>> GetBookingsByLawyerAsync(int lawyerId);
    }
}
