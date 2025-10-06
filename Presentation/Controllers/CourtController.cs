using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared.CaseDtos;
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
    public class CourtController(IServiceManager serviceManager, IMessageService messageService) : ControllerBase
    {
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CourtDto courtDto)
        {
            var Court = await serviceManager.CourtService.CreateCourtAsync(courtDto);


            if (Court.result)
            {
                return Ok(new { Message = Court.message });
            }

            return BadRequest(new { Message = Court.message });
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<PaginatedResult<CourtDto>>> GetAll([FromQuery] int pageIndex = 1)
        {
            var Courts = await serviceManager.CourtService.GetAllCourtsAsync(pageIndex);
            if (Courts != null)
            {
                return Ok(Courts);
            }
            return NotFound(messageService.GetMessage("ValueNotFound"));
        }

        [HttpGet("GetById")]
        public async Task<ActionResult> GetById([FromQuery] int courtId)
        {
            var Court = await serviceManager.CourtService.GetCourtByIdAsync(courtId);
            if (Court != null)
                return Ok(Court);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromQuery] int courtId, [FromBody] CourtDto request)
        {
            var Court = await serviceManager.CourtService.UpdateCourtAsync(courtId, request);
            if (Court.result)
            {
                return Ok(new { Message = Court.message });
            }

            return NotFound(new { Message = Court.message });
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] int courtId)
        {
            var Court = await serviceManager.CourtService.DeleteCourtAsync(courtId);

            if (Court.result)
                return Ok(new { Message = Court.message });
            return NotFound(new { Message = Court.message });
        }

        [HttpGet("Search")]
        public async Task<ActionResult<PaginatedResult<CourtDto>>> Search([FromQuery] string input, [FromQuery] int pageIndex = 1)
        {
            var Court = await serviceManager.CourtService.SearchCourtsAsync(input, pageIndex);
            return Ok(Court);
        }

        [HttpGet("{courtId:int}/Hearings")]
        public async Task<ActionResult<PaginatedResult<HearingDto>>> GetHearingsByCourtId(int courtId, [FromQuery] int pageIndex = 1)
        {
            var result = await serviceManager.CourtService.GetHearingsByCourtIdAsync(courtId, pageIndex);
            return Ok(result);
        }

        [HttpGet("{courtId:int}/HasHearings")]
        public async Task<IActionResult> CourtHasHearings(int courtId)
        {
            var result = await serviceManager.CourtService.CourtHasHearingsAsync(courtId);
            return Ok(result);
        }

        [HttpGet("UpcomingHearings")]
        public async Task<ActionResult<PaginatedResult<CourtDto>>> GetCourtsWithUpcomingHearings([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, [FromQuery] int pageIndex = 1)
        {
            var result = await serviceManager.CourtService.GetCourtsWithUpcomingHearingsAsync(fromDate, toDate, pageIndex);
            return Ok(result);
        }
    }
}
