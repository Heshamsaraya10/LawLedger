using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared.CaseDtos;
using Shared.ClientDtos;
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
    public class CaseController(IServiceManager serviceManager, IMessageService messageService) : ControllerBase
    {
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] CaseDto caseResultDto)
        {
            var Case = await serviceManager.CaseService.CreateCaseAsync(caseResultDto);

            if (Case.result)
            {
                return Ok(new { Message = Case.message });
            }

            return BadRequest(new { Message = Case.message });
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<PaginatedResult<CaseDto>>> GetAll([FromQuery] int pageIndex = 1)
        {
            var Cases = await serviceManager.CaseService.GetAllCasesAsync(pageIndex);
            if (Cases != null)
            {
                return Ok(Cases);
            }
            return NotFound(messageService.GetMessage("ValueNotFound"));
        }

        [HttpGet("GetById")]
        public async Task<ActionResult> GetById([FromQuery] int caseId)
        {
            var Case = await serviceManager.CaseService.GetCasesByIdAsync(caseId);
            if (Case != null)
                return Ok(Case);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromQuery] int caseId, [FromBody] CaseDto request)
        {
            var Case = await serviceManager.CaseService.UpdateCaseAsync(caseId, request);
            if (Case.result)
            {
                return Ok(new { Message = Case.message });
            }

            return NotFound(new { Message = Case.message });
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] int caseId)
        {
            var Case = await serviceManager.CaseService.DeleteCaseAsync(caseId);

            if (Case.result)
                return Ok(new { Message = Case.message });
            return NotFound(new { Message = Case.message });
        }

        [HttpPut("RestoreDeleted")]
        public async Task<IActionResult> RestoreDeleted([FromQuery] int caseId)
        {
            var Case = await serviceManager.CaseService.RestoreCaseAsync(caseId);

            if (Case.result)
            {
                return Ok(new { Message = Case.message });
            }

            return NotFound(new { Message = Case.message });
        }
    }
}
