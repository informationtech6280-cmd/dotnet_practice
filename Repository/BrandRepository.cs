using Microsoft.EntityFrameworkCore;
using practice_webAPI.Data;
using practice_webAPI.Interface;
using practice_webAPI.Modals;

namespace practice_webAPI.Repository
{
    public class BrandRepository:GenericRepository<Brand>,IBrandRepository
    {
        public BrandRepository(ApplicationDbContext context)
            : base(context)
        {
        }

        public async Task<bool> ExistsAsync(string name)
        {
            return await _context.Brands
               .AnyAsync(x => x.Name == name);
        }

        public async Task<IEnumerable<Brand>> GetActiveBrandsAsync()
        {
            return await _context.Brands
               .Where(x => x.IsActive)
               .OrderBy(x => x.Name)
               .ToListAsync();
        }
    }
}
