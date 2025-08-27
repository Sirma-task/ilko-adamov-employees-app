using EmployeesApp.Domain.Entities;

namespace EmployeesApp.Application.Interfaces
{
    public interface ICsvEmployeeProjectParser
    {
        EmployeeProject Parse(string line);
    }
}
