using DocumentManagement.Features.Data.Models;

namespace DocumentManagement.Features.Repositories.Interfaces
{
    public interface IDocumentTypeRepository
    {
        Task<List<DocumentType>> GetAllAsync();
        Task<DocumentType?> GetByIdAsync(int id);
        Task AddAsync(DocumentType type);
        Task UpdateAsync(DocumentType type);
        Task DeleteAsync(int id);
    }
}
