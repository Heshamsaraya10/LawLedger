using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Services.Abstraction;
using Services.Abstractions;
using Shared.ClientDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ClientService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IMessageService messageService,
        IClientRepository clientRepository
        ) : IClientService
    {
        public async Task<ServiceResult> CreateClientAsync(ClientDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.NameArabic))
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));

            var isExists = await clientRepository.GetAsync(c => c.NameArabic == request.NameArabic && c.IsDeleted == false);

            if (isExists != null)
                return ServiceResult.Failure(messageService.GetMessage("ClientExists"));

            var client = mapper.Map<Client>(request);

            await clientRepository.AddAsync(client);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("RegisterSuccessfully"));
        }

        public async Task<ServiceResult> DeleteClientAsync(int clientId)
        {
            if (clientId != 0)
            {
                var client = await clientRepository.GetAsync(ic => ic.Id == clientId && ic.IsDeleted == false);

                if (client != null)
                {
                    client.IsDeleted = true;
                    clientRepository.Update(client);
                    await unitOfWork.SaveChangesAsync();

                    return ServiceResult.Success(messageService.GetMessage("DeleteSuccessfully"));
                }
            }

            return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
        }

        public async Task<PaginatedResult<ClientDto>> GetAllClientsAsync(int pageIndex)
        {
            var query = clientRepository.GetAll()
                .Where(c => c.IsDeleted == false)
                .Include(c => c.Cases)
                .OrderBy(c => c.NameArabic)
                .ProjectTo<ClientDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(query, pageIndex);
        }

        public async Task<ClientDto> GetClientsByIdAsync(int clientId)
        {
            var client = await clientRepository.GetAsync(c => c.Id == clientId && c.IsDeleted == false
            , include: c => c.Include(cl => cl.Cases));

            if(client != null)
            {
                var clientRes= mapper.Map<ClientDto>(client);
                return clientRes;
            }
            return null;
        }

        public async Task<ClientWithCasesDto> GetClientWithCasesAsync(int clientId)
        {
            var client = await clientRepository.GetAll().AsNoTracking()
                 .Where(c => c.Id == clientId && !c.IsDeleted)
                 .Include(c => c.Cases)
                 .FirstOrDefaultAsync();

            if (client == null)
                return null;

            return mapper.Map<ClientWithCasesDto>(client);
        }

        public async Task<ServiceResult> RestoreClientAsync(int clientId)
        {
            if (clientId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            var client = await clientRepository.GetAsync(c => c.Id == clientId && c.IsDeleted == true);

            if (client == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            client.IsDeleted = false;
            clientRepository.Update(client);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("RestoreSuccessfully"));

        }

        public async Task<PaginatedResult<ClientDto>> SearchClientsAsync(string input, int pageIndex)
        {
            if (!string.IsNullOrEmpty(input))
            {
                int.TryParse(input, out int id);

                var clients = clientRepository.AsQueryable(ic =>
                    (ic.Id == id || ic.NameArabic.Contains(input) || ic.NameEnglish.Contains(input)) && ic.IsDeleted == false);

                if (clients.Any())
                {
                    var res = clients.OrderBy(i => i.Id)
                        .ProjectTo<ClientDto>(mapper.ConfigurationProvider);

                    return await PaginationHelper.CreateAsync(res, pageIndex);
                }
            }
            return null;
        }

        public async Task<ServiceResult> UpdateClientAsync(int clientId, ClientDto request)
        {
            if(clientId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            if (request == null || string.IsNullOrWhiteSpace(request.NameArabic))
            {
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));
            }

            var client = await clientRepository.GetAsync(c => c.Id == clientId && c.IsDeleted == false);

            if (client == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            mapper.Map(request, client);
            clientRepository.Update(client);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("UpdateSuccessfully"));

        }

    }
}
