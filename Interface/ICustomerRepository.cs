using practice_webAPI.Modals;

namespace practice_webAPI.Interface
{
    public interface ICustomerRepository:IGenericRepository<Customer>
    {
        Task<Customer?> GetByEmailAsync(string email);

        Task<bool> EmailExistsAsync(string email);
    }
}
