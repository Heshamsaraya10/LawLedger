using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared.BookingDtos;
using Shared.CaseDtos;
using Shared.Enums;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultationBookingController(IServiceManager serviceManager, IMessageService messageService) : ControllerBase
    {
        [HttpPost("Add")]
        public async Task<IActionResult> Create([FromBody] ConsultationBookingDto consultationBookingDto)
        {
            var Case = await serviceManager.ConsultationBookingService.CreateBookingAsync(consultationBookingDto);

            if (Case.result)
            {
                return Ok(new { Message = Case.message });
            }

            return BadRequest(new { Message = Case.message });
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<PaginatedResult<ConsultationBookingDto>>> GetAll([FromQuery] int pageIndex = 1)
        {
            var bookings = await serviceManager.ConsultationBookingService.GetAllBookingsAsync(pageIndex);
            if (bookings != null)
                return Ok(bookings);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpGet("GetById")]
        public async Task<IActionResult> GetById([FromQuery] int bookingId)
        {
            var booking = await serviceManager.ConsultationBookingService.GetBookingByIdAsync(bookingId);
            if (booking != null)
                return Ok(booking);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpGet("GetByClient")]
        public async Task<IActionResult> GetByClient([FromQuery] int clientId)
        {
            var bookings = await serviceManager.ConsultationBookingService.GetBookingsByClientAsync(clientId);
            if (bookings != null)
                return Ok(bookings);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpGet("GetByLawyer")]
        public async Task<IActionResult> GetByLawyer([FromQuery] int lawyerId)
        {
            var bookings = await serviceManager.ConsultationBookingService.GetBookingsByLawyerAsync(lawyerId);
            if (bookings != null)
                return Ok(bookings);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }
        [HttpPut("UpdateStatus")]
        public async  Task<IActionResult> UpdateStatus([FromQuery] int bookingId, [FromQuery] BookingStatus status)
        {
            var result = await serviceManager.ConsultationBookingService.UpdateBookingStatusAsync(bookingId, status);

            if (result.result)
                return Ok(new { Message = result.message });

            return BadRequest(new { Message = result.message });
        }
    }
}
