using EmployeesApp.Domain.Entities;

namespace EmployeesApp.Application.Interfaces
{
    public interface IEmployeeProjectRepository
    {
        Task<IEnumerable<EmployeeProject>> GetAllAsync();
        Task LoadFromFileAsync(string filePath);
    }
}
