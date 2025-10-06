using Shared.ClientDtos;
using Shared.CaseDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstraction
{
    public interface IClientService
    {
        Task<ServiceResult> CreateClientAsync(ClientDto request);
        Task<PaginatedResult<ClientDto>> GetAllClientsAsync(int pageIndex);
        Task<ClientDto> GetClientsByIdAsync(int clientId);
        Task<ServiceResult> UpdateClientAsync(int clientId, ClientDto request);
        Task<ServiceResult> DeleteClientAsync(int clientId);
        Task<ServiceResult> RestoreClientAsync(int clientId);
        Task<ClientWithCasesDto> GetClientWithCasesAsync(int clientId);
        Task<PaginatedResult<ClientDto>> SearchClientsAsync(string input, int pageIndex);
    }
}
