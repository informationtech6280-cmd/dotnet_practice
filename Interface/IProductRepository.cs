using practice_webAPI.Helper;
using practice_webAPI.Modals;

namespace practice_webAPI.Interface
{
    public interface IProductRepository:IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetActiveProductsAsync();
        Task<IEnumerable<Product>> GetProductsWithDetailsAsync();
        Task<IEnumerable<Product>> GetPagedProductsAsync(int page, int pageSize);
        //Task<IEnumerable<Product>> SearchProductsAsync(string search);
        Task<IEnumerable<Product>> GetProductsAsync(ProductQueryParams queryParams);
    }
}
