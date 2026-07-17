using Microsoft.EntityFrameworkCore;
using practice_webAPI.Data;
using practice_webAPI.Interface;
using practice_webAPI.Modals;

namespace practice_webAPI.Repository
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context)
           : base(context)
        {
        }

        public async Task<bool> ExistsAsync(string name)
        {
            return await _context.Categories
               .AnyAsync(x => x.Name == name);
        }

        public async Task<IEnumerable<Category>> GetActiveCategoriesAsync()
        {
            return await _context.Categories
               .Where(x => x.IsActive)
               .OrderBy(x => x.Name)
               .ToListAsync();
        }
    }
}
