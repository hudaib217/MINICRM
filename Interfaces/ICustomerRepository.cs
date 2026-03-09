using MiniCRM.Models;

namespace MiniCRM.Interfaces
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetAllAsync();
    }
}
