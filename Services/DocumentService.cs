using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Contracts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Services.Abstractions;
using Shared.ClientDtos;
using Shared.DocumentDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class DocumentService
        (
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IMessageService messageService,
        IDocumentRepository documentRepository
        ) : IDocumentService
    {
        public async Task<ServiceResult> CreateDocumentAsync(DocumentDto request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.FileNameAr))
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));

            var isExists = await documentRepository.GetAsync(c => c.FileNameAr == request.FileNameAr && c.IsDeleted == false);
            
            if (isExists != null)
                return ServiceResult.Failure(messageService.GetMessage("DocumentExists"));

            var document = mapper.Map<Document>(request);

            await documentRepository.AddAsync(document);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("RegisterSuccessfully"));

        }

        public async Task<ServiceResult> DeleteDocumentAsync(int documentId)
        {
            {
                var document = await documentRepository.GetAsync(ic => ic.Id == documentId && ic.IsDeleted == false);

                if (document != null)
                {
                    document.IsDeleted = true;
                    documentRepository.Update(document);
                    await unitOfWork.SaveChangesAsync();

                    return ServiceResult.Success(messageService.GetMessage("DeleteSuccessfully"));
                }
            }

            return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
        }

        public async Task<PaginatedResult<DocumentDto>> GetAllDocumentsAsync(int pageIndex)
        {
            var query = documentRepository.GetAll()
                  .Where(c => c.IsDeleted == false)
                  .Include(c => c.Case)
                  .OrderBy(c => c.FileNameAr)
                  .ProjectTo<DocumentDto>(mapper.ConfigurationProvider);

            return await PaginationHelper.CreateAsync(query, pageIndex);
        }
        

        public async Task<DocumentDto> GetDocumentByIdAsync(int documentId)
        {
            var document = await documentRepository.GetAsync(c => c.Id == documentId && c.IsDeleted == false
                , include: c => c.Include(cl => cl.Case));

            if (document != null)
            {
                var documentRes = mapper.Map<DocumentDto>(document);
                return documentRes;
            }
            return null;
        }

        public async Task<ServiceResult> RestoreDocumentAsync(int documentId)
        {
            if (documentId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            var document = await documentRepository.GetAsync(c => c.Id == documentId && c.IsDeleted == true);

            if (document == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            document.IsDeleted = false;
            documentRepository.Update(document);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("RestoreSuccessfully"));
        }

        public async Task<ServiceResult> UpdateDocumentAsync(int documentId, DocumentDto request)
        {
            if (documentId == 0)
            {
                return ServiceResult.Failure(messageService.GetMessage("InvalidId"));
            }

            if (request == null || string.IsNullOrWhiteSpace(request.FileNameAr))
            {
                return ServiceResult.Failure(messageService.GetMessage("EmptyValue"));
            }

            var client = await documentRepository.GetAsync(c => c.Id == documentId && c.IsDeleted == false);

            if (client == null)
            {
                return ServiceResult.Failure(messageService.GetMessage("ValueNotFound"));
            }

            mapper.Map(request, client);
            documentRepository.Update(client);
            await unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(messageService.GetMessage("UpdateSuccessfully"));
        }
    }
}
