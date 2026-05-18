using DocumentManagement.Features.Data;
using DocumentManagement.Features.Data.Models;
using DocumentManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Features.Repositories.Implementations
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public DocumentRepository(IDbContextFactory<AppDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<List<Document>> GetAllAsync()
        {
            using var _context = _factory.CreateDbContext();
            return await _context.Documents
                .Include(d => d.Type)
                .Include(d => d.Owner)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }

        public async Task<Document?> GetByIdAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            return await _context.Documents
                .Include(d => d.Type)
                .Include(d => d.Owner)
                .Include(d => d.Uploads)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task AddAsync(Document document)
        {
            using var _context = _factory.CreateDbContext();
            _context.Documents.Add(document);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Document document)
        {
            using var _context = _factory.CreateDbContext();
            _context.Documents.Update(document);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            using var _context = _factory.CreateDbContext();
            var document = await _context.Documents.FindAsync(id);
            if (document != null)
            {
                _context.Documents.Remove(document);
                await _context.SaveChangesAsync();
            }
        }
    }
}
