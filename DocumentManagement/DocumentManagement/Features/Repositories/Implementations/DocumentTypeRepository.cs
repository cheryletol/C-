using DocumentManagement.Features.Data;
using DocumentManagement.Features.Data.Models;
using DocumentManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Features.Repositories.Implementations
{
    public class DocumentTypeRepository : IDocumentTypeRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public DocumentTypeRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<List<DocumentType>> GetAllAsync()
        {
            using var _context = _factory.CreateDbContext();
            return await _context.DocumentTypes.ToListAsync();
        }

        public async Task<DocumentType?> GetByIdAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            return await _context.DocumentTypes.FindAsync(id);
        }

        public async Task AddAsync(DocumentType type)
        {
            using var _context = _factory.CreateDbContext();
            _context.DocumentTypes.Add(type);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(DocumentType type)
        {
            using var _context = _factory.CreateDbContext();
            _context.DocumentTypes.Update(type);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            var type = await _context.DocumentTypes.FindAsync(id);
            if (type != null)
            {
                _context.DocumentTypes.Remove(type);
                await _context.SaveChangesAsync();
            }
        }
    }
}
