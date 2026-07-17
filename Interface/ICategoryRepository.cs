using practice_webAPI.Modals;

namespace practice_webAPI.Interface
{
    public interface ICategoryRepository:IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetActiveCategoriesAsync();

        Task<bool> ExistsAsync(string name);
    }
}
