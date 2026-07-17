using practice_webAPI.Modals;

namespace practice_webAPI.Interface
{
    public interface IBrandRepository:IGenericRepository<Brand>
    {
        Task<IEnumerable<Brand>> GetActiveBrandsAsync();

        Task<bool> ExistsAsync(string name);
    }
}
