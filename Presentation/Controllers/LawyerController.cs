using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared.ClientDtos;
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
    public class LawyerController(IServiceManager serviceManager, IMessageService messageService) : ControllerBase
    {
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] LawyerDto lawyerDto)
        {
            var lawyer = await serviceManager.LawyerService.CreateLawyerAsync(lawyerDto);

            if (lawyer.result)
            {
                return Ok(new { Message = lawyer.message });
            }

            return BadRequest(new { Message = lawyer.message });
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<PaginatedResult<LawyerDto>>> GetAll([FromQuery] int pageIndex = 1)
        {
            var lawyers = await serviceManager.LawyerService.GetAllLawyersAsync(pageIndex);
            if (lawyers != null)
            {
                return Ok(lawyers);
            }
            return NotFound(messageService.GetMessage("ValueNotFound"));
        }

        [HttpGet("GetById")]
        public async Task<ActionResult> GetById([FromQuery] int lawyerId)
        {
            var lawyer = await serviceManager.LawyerService.GetLawyersByIdAsync(lawyerId);
            if (lawyer != null)
                return Ok(lawyer);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpGet("GetLawyerWithCases")]
        public async Task<ActionResult> GetClientWithCases([FromQuery] int lawyerId)
        {
            var lawyer = await serviceManager.LawyerService.GetLawyerWithCasesAsync(lawyerId);
            if (lawyer != null)
                return Ok(lawyer);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromQuery] int lawyerId, [FromBody] LawyerDto request)
        {
            var lawyer = await serviceManager.LawyerService.UpdateLawyersAsync(lawyerId, request);
            if (lawyer.result)
            {
                return Ok(new { Message = lawyer.message });
            }

            return NotFound(new { Message = lawyer.message });
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] int lawyerId)
        {
            var lawyer = await serviceManager.LawyerService.DeleteLawyerAsync(lawyerId);

            if (lawyer.result)
                return Ok(new { Message = lawyer.message });
            return NotFound(new { Message = lawyer.message });
        }

        [HttpPut("RestoreDeleted")]
        public async Task<IActionResult> RestoreDeleted([FromQuery] int lawyerId)
        {
            var lawyer = await serviceManager.LawyerService.RestoreLawyerAsync(lawyerId);

            if (lawyer.result)
            {
                return Ok(new { Message = lawyer.message });
            }

            return NotFound(new { Message = lawyer.message });
        }

        [HttpGet("search")]
        public async Task<ActionResult<PaginatedResult<LawyerDto>>> Search([FromQuery] string input, [FromQuery] int pageIndex = 1)
        {
            var lawyer = await serviceManager.ClientService.SearchClientsAsync(input, pageIndex);
            if (lawyer != null)
                return Ok(lawyer);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpPost("Rate")]
        public async Task<IActionResult> Rate([FromBody] LawyerRatingDto ratingDto)
        {
            if (ratingDto == null)
                return BadRequest(new { Message = messageService.GetMessage("EmptyValue") });

            var result = await serviceManager.LawyerService.RateLawyerAsync(
               ratingDto.LawyerId,
               ratingDto.ClientId,
               ratingDto.Score,
               ratingDto.Comment
           );

            if (result.result)
                return Ok(new { Message = result.message });

            return BadRequest(new { Message = result.message });
        }

        [HttpGet("{lawyerId}/AverageRating")]
        public async Task<IActionResult> GetAverageRating([FromRoute] int lawyerId)
        {
            var avgRating = await serviceManager.LawyerService.GetLawyerAverageRatingAsync(lawyerId);
            return Ok(new { LawyerId = lawyerId, AverageRating = avgRating });
        }

        [HttpGet("{lawyerId}/Ratings")]
        public async Task<IActionResult> GetRatings([FromRoute] int lawyerId)
        {
            var ratings = await serviceManager.LawyerService.GetLawyerRatingsAsync(lawyerId);
            if (ratings != null && ratings.Any())
                return Ok(ratings);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }
    }
}
