using MusicStore.Entities;

namespace MusicStore.Repositories.Abstractions;

public interface ICustomerRepository : IRepositoryBase<Customer>
{
    Task<Customer?> GetByEmailAsync(string email);
}