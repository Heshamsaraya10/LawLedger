using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared.CourtDtos;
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
    public class HearingController(IServiceManager serviceManager, IMessageService messageService) : ControllerBase
    {
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] HearingDto hearingDto)
        {
            var Hearing = await serviceManager.HearingService.CreateHearingAsync(hearingDto);


            if (Hearing.result)
            {
                return Ok(new { Message = Hearing.message });
            }

            return BadRequest(new { Message = Hearing.message });
        }


        [HttpGet("GetAll")]
        public async Task<ActionResult<PaginatedResult<HearingDto>>> GetAll([FromQuery] int pageIndex = 1)
        {
            var Hearings = await serviceManager.HearingService.GetAllHearingsAsync(pageIndex);
            if (Hearings != null)
            {
                return Ok(Hearings);
            }
            return NotFound(messageService.GetMessage("ValueNotFound"));
        }

        [HttpGet("GetById")]
        public async Task<ActionResult> GetById([FromQuery] int hearingId)
        {
            var Hearing = await serviceManager.HearingService.GetHearingByIdAsync(hearingId);
            if (Hearing != null)
                return Ok(Hearing);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromQuery] int hearingId, [FromBody] HearingDto request)
        {
            var Hearing = await serviceManager.HearingService.UpdateHearingAsync(hearingId, request);
            if (Hearing.result)
            {
                return Ok(new { Message = Hearing.message });
            }

            return NotFound(new { Message = Hearing.message });
        }


        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] int hearingId)
        {
            var Hearing = await serviceManager.HearingService.DeleteHearingAsync(hearingId);

            if (Hearing.result)
                return Ok(new { Message = Hearing.message });
            return NotFound(new { Message = Hearing.message });
        }
    }
}
