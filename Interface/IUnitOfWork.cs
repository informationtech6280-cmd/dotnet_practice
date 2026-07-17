namespace practice_webAPI.Interface
{
    public interface IUnitOfWork:IDisposable
    {
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }
        IBrandRepository Brands { get; }
        ICustomerRepository Customers { get; }

        Task<int> CompleteAsync();
    }
}
