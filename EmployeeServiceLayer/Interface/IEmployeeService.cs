
using EmployeeServiceLayer.Models;

namespace EmployeeServiceLayer.Interface
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync(int pageNumber, int pageSize);
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> AddAsync(Employee employee);
        Task<Employee> UpdateAsync(Employee employee);
        Task DeleteAsync(int id);
    }
}
