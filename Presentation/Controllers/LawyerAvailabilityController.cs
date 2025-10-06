using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared.LawyerDtos;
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
    public class LawyerAvailabilityController(IServiceManager serviceManager, IMessageService messageService) : ControllerBase
    {
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] LawyerAvailabilityDto request)
        {
            var result = await serviceManager.lawyerAvailabilityService.AddAvailabilityAsync(request);

            if (result.result)
                return Ok(new { Message = result.message });

            return BadRequest(new { Message = result.message });
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<PaginatedResult<LawyerAvailabilityDto>>> GetAll([FromQuery] int pageIndex = 1)
        {
            var availabilities = await serviceManager.lawyerAvailabilityService.GetAllAvailabilitiesAsync(pageIndex);

            if (availabilities != null)
                return Ok(availabilities);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpGet("GetByLawyer")]
        public async Task<IActionResult> GetByLawyer([FromQuery] int lawyerId)
        {
            var availabilities = await serviceManager.lawyerAvailabilityService.GetAvailabilityByLawyerAsync(lawyerId);

            if (availabilities != null)
                return Ok(availabilities);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromQuery] int id, [FromBody] LawyerAvailabilityDto request)
        {
            var result = await serviceManager.lawyerAvailabilityService.UpdateAvailabilityAsync(id, request);

            if (result.result)
                return Ok(new { Message = result.message });

            return NotFound(new { Message = result.message });
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] int id)
        {
            var result = await serviceManager.lawyerAvailabilityService.DeleteAvailabilityAsync(id);

            if (result.result)
                return Ok(new { Message = result.message });

            return NotFound(new { Message = result.message });
        }
    }
}
