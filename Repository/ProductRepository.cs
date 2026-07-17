using Microsoft.EntityFrameworkCore;
using practice_webAPI.Data;
using practice_webAPI.Helper;
using practice_webAPI.Interface;
using practice_webAPI.Modals;

namespace practice_webAPI.Repository
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context)
            : base(context)
        {
        }
        public async Task<IEnumerable<Product>> GetActiveProductsAsync()
        {
            return await _context.Products
        .Include(p => p.Brands)
        .Include(p => p.Categories)
        .Where(x => x.IsActive)
        .ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetProductsWithDetailsAsync()
        {
            return await _context.Products
                .Include(p => p.Categories)
                .Include(p => p.Brands)
                .ToListAsync();
        }
        public async Task<IEnumerable<Product>> GetPagedProductsAsync(int page, int pageSize)
        {
            return await _context.Products
                .Include(p => p.Brands)
                .Include(p => p.Categories)
                .Where(p => p.IsActive)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        //public async Task<IEnumerable<Product>> SearchProductsAsync(string search)
        //{
        //    return await _context.Products
        //        .Include(p => p.Brands)
        //        .Include(p => p.Categories)
        //        .Where(p => p.IsActive &&
        //                    p.Title.Contains(search))
        //        .ToListAsync();
        //}
        public async Task<IEnumerable<Product>> GetProductsAsync(ProductQueryParams queryParams)
        {
            var query = _context.Products
                .Include(p => p.Brands)
                .Include(p => p.Categories)
                .Where(p => p.IsActive)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                query = query.Where(p => p.Title.Contains(queryParams.Search));
            }

            if (queryParams.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryID == queryParams.CategoryId);
            }

            if (queryParams.BrandId.HasValue)
            {
                query = query.Where(p => p.BrandID == queryParams.BrandId);
            }

            if (!string.IsNullOrWhiteSpace(queryParams.SortBy))
            {
                switch (queryParams.SortBy.ToLower())
                {
                    case "price":
                        query = query.OrderBy(p => p.Price);
                        break;

                    case "-price":
                        query = query.OrderByDescending(p => p.Price);
                        break;

                    case "title":
                        query = query.OrderBy(p => p.Title);
                        break;

                    case "-title":
                        query = query.OrderByDescending(p => p.Title);
                        break;
                }
            }

            query = query
                .Skip((queryParams.PageNumber - 1) * queryParams.PageSize)
                .Take(queryParams.PageSize);

            return await query.ToListAsync();
        }
    }
}
