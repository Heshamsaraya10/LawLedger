using Shared.CaseDtos;
using Shared.DocumentDtos;
using Shared.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IDocumentService
    {
        Task<ServiceResult> CreateDocumentAsync(DocumentDto request);
        Task<PaginatedResult<DocumentDto>> GetAllDocumentsAsync(int pageIndex);
        Task<DocumentDto> GetDocumentByIdAsync(int documentId);
        Task<ServiceResult> UpdateDocumentAsync(int documentId, DocumentDto request);
        Task<ServiceResult> DeleteDocumentAsync(int documentId);
        Task<ServiceResult> RestoreDocumentAsync(int documentId);
    }
}
