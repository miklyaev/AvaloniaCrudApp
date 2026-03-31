using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DbService.Models;
using Serilog;

namespace DbService.Repositories
{
    public class AuthorRepository : IRepository<TAuthor>
    {
        private readonly LearnDbContext _context;

        public AuthorRepository(LearnDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TAuthor>> GetAllAsync()
        {
            Log.Debug("Query: GetAll TAuthors");
            //var result = await Task.Run(() =>_context.TAuthors.ToList()).ConfigureAwait(true);
            return await _context.TAuthors.ToListAsync();
        }

        public async Task<TAuthor?> GetByIdAsync(int id)
        {
            Log.Debug("Query: GetById TAuthor {AuthorId}", id);
            return await _context.TAuthors.FindAsync(id);
        }

        public async Task AddAsync(TAuthor entity)
        {
            Log.Information("Adding new TAuthor: {Name}", entity.Name);
            await _context.TAuthors.AddAsync(entity);
            await _context.SaveChangesAsync();
            Log.Information("Added TAuthor with id {AuthorId}", entity.AuthorId);
        }

        public async Task UpdateAsync(TAuthor entity)
        {
            Log.Information("Updating TAuthor id {AuthorId}", entity.AuthorId);
            _context.TAuthors.Update(entity);
            await _context.SaveChangesAsync();
            Log.Information("Updated TAuthor id {AuthorId}", entity.AuthorId);
        }

        public async Task DeleteAsync(int id)
        {
            Log.Information("Deleting TAuthor id {AuthorId}", id);
            var author = await _context.TAuthors.FindAsync(id);
            if (author != null)
            {
                _context.TAuthors.Remove(author);
                await _context.SaveChangesAsync();
                Log.Information("Deleted TAuthor id {AuthorId}", id);
            }
            else
            {
                Log.Warning("TAuthor id {AuthorId} not found for delete", id);
            }
        }
    }
}
