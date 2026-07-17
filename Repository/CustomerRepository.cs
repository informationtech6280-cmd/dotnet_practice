using Microsoft.EntityFrameworkCore;
using practice_webAPI.Data;
using practice_webAPI.Interface;
using practice_webAPI.Modals;

namespace practice_webAPI.Repository
{
    public class CustomerRepository:GenericRepository<Customer>,ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context)
             : base(context)
        {
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Customers
               .AnyAsync(x => x.Email == email);
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _context.Customers
               .FirstOrDefaultAsync(x => x.Email == email);
        }
    }
}
