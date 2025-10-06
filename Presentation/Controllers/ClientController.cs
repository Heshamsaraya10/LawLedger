using Microsoft.AspNetCore.Mvc;
using Services.Abstractions;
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
    public class ClientController(IServiceManager serviceManager , IMessageService messageService) : ControllerBase
    {
        [HttpPost("Add")]
        public async Task<IActionResult> Add([FromBody] ClientDto clientResultDto)
        {
            var client = await serviceManager.ClientService.CreateClientAsync(clientResultDto);

            if (client.result)
            {
                return Ok(new { Message = client.message });
            }

            return BadRequest(new { Message = client.message });
        }

        [HttpGet("GetAll")]
        public async Task<ActionResult<PaginatedResult<ClientDto>>> GetAll([FromQuery] int pageIndex = 1)
        {
            var clients = await serviceManager.ClientService.GetAllClientsAsync(pageIndex);
            if (clients != null)
            {
                return Ok(clients);
            }
            return NotFound(messageService.GetMessage("ValueNotFound"));
        }

        [HttpGet("GetById")]
        public async Task<ActionResult> GetById([FromQuery] int clientId)
        {
            var client = await serviceManager.ClientService.GetClientsByIdAsync(clientId);
            if (client != null)
                return Ok(client);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpGet("GetClientWithCases")]
        public async Task<ActionResult> GetClientWithCases([FromQuery] int clientId)
        {
            var client = await serviceManager.ClientService.GetClientWithCasesAsync(clientId);
            if (client != null)
                return Ok(client);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update([FromQuery] int clientId, [FromBody] ClientDto request)
        {
            var client = await serviceManager.ClientService.UpdateClientAsync(clientId, request);
            if (client.result)
            {
                return Ok(new { Message = client.message });
            }

            return NotFound(new { Message = client.message });
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> Delete([FromQuery] int clientId)
        {
            var client = await serviceManager.ClientService.DeleteClientAsync(clientId);

            if (client.result)
                return Ok(new { Message = client.message });
            return NotFound(new { Message = client.message });
        }

        [HttpPut("RestoreDeleted")]
        public async Task<IActionResult> RestoreDeleted([FromQuery] int clientId)
        {
            var client = await serviceManager.ClientService.RestoreClientAsync(clientId);

            if (client.result)
            {
                return Ok(new { Message = client.message });
            }

            return NotFound(new { Message = client.message });
        }

        [HttpGet("search")]
        public async Task<ActionResult<PaginatedResult<ClientDto>>> Search([FromQuery] string input, [FromQuery] int pageIndex = 1)
        {
            var client = await serviceManager.ClientService.SearchClientsAsync(input, pageIndex);
            if (client != null)
                return Ok(client);

            return NotFound(new { Message = messageService.GetMessage("ValueNotFound") });
        }
    }

    
}