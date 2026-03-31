using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DbService.Models;
using Serilog;

namespace DbService.Repositories
{
    public class BookRepository : IRepository<TBook>
    {
        private readonly LearnDbContext _context;

        public BookRepository(LearnDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TBook>> GetAllAsync()
        {
            Log.Debug("Query: GetAll TBooks with Author");
            return await _context.TBooks.Include(b => b.Author).ToListAsync();
        }

        public async Task<TBook?> GetByIdAsync(int id)
        {
            Log.Debug("Query: GetById TBook {BookId}", id);
            return await _context.TBooks.Include(b => b.Author).FirstOrDefaultAsync(b => b.BookId == id);
        }

        public async Task AddAsync(TBook entity)
        {
            Log.Information("Adding new TBook: {Title}", entity.Title);
            await _context.TBooks.AddAsync(entity);
            await _context.SaveChangesAsync();
            Log.Information("Added TBook with id {BookId}", entity.BookId);
        }

        public async Task UpdateAsync(TBook entity)
        {
            Log.Information("Updating TBook id {BookId}", entity.BookId);
            _context.TBooks.Update(entity);
            await _context.SaveChangesAsync();
            Log.Information("Updated TBook id {BookId}", entity.BookId);
        }

        public async Task DeleteAsync(int id)
        {
            Log.Information("Deleting TBook id {BookId}", id);
            var book = await _context.TBooks.FindAsync(id);
            if (book != null)
            {
                _context.TBooks.Remove(book);
                await _context.SaveChangesAsync();
                Log.Information("Deleted TBook id {BookId}", id);
            }
            else
            {
                Log.Warning("TBook id {BookId} not found for delete", id);
            }
        }
    }
}
