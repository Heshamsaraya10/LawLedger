using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
using Shared.ClientDtos;
using Shared.DocumentDtos;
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
    public class DocumentController(IServiceManager serviceManager, IMessageService messageService) : ControllerBase
    {
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] DocumentDto documentDto)
        {
            var document = await serviceManager.DocumentService.CreateDocumentAsync(documentDto);

            if (document.result)
            {
                return Ok(new { Message = document.message });
            }

            return BadRequest(new { Message = document.message });
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<PaginatedResult<DocumentDto>>> GetAll([FromQuery] int pageIndex = 1)
        {
            var documents = await serviceManager.DocumentService.GetAllDocumentsAsync(pageIndex);
            if (documents != null)
            {
                return Ok(documents);
            }
            return NotFound(messageService.GetMessage("ValueNotFound"));
        }

        [HttpGet("GetById")]
        public async Task<ActionResult> GetById([FromQuery] int documentId)
        {
            var document = await serviceManager.DocumentService.GetDocumentByIdAsync(documentId);
            if (document != null)
                return Ok(document);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromQuery] int documentId, [FromBody] DocumentDto request)
        {
            var document = await serviceManager.DocumentService.UpdateDocumentAsync(documentId, request);
            if (document.result)
            {
                return Ok(new { Message = document.message });
            }

            return NotFound(new { Message = document.message });
        }


        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] int documentId)
        {
            var document = await serviceManager.DocumentService.DeleteDocumentAsync(documentId);

            if (document.result)
                return Ok(new { Message = document.message });
            return NotFound(new { Message = document.message });
        }

        [HttpPut("RestoreDeleted")]
        public async Task<IActionResult> RestoreDeleted([FromQuery] int documentId)
        {
            var document = await serviceManager.DocumentService.RestoreDocumentAsync(documentId);

            if (document.result)
            {
                return Ok(new { Message = document.message });
            }

            return NotFound(new { Message = document.message });
        }

    }
}
