using EmployeesApp.Application.Interfaces;
using EmployeesApp.Application.DTOs;
using Microsoft.Extensions.Logging;

namespace EmployeesApp.Application.Services
{
    public class EmployeePairService
    {
        private readonly IEmployeeProjectRepository _repository;
        private readonly ILogger<EmployeePairService> _logger;

        public EmployeePairService(IEmployeeProjectRepository repository, ILogger<EmployeePairService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<List<EmployeePairDto>> FindLongestWorkingPairsAsync()
        {
            var projects = await _repository.GetAllAsync();

            var results = projects.GroupBy(p => p.ProjectId).SelectMany(group => 
            {
                var projectEmployees = group.ToList();

                // Generate all unique employee pairs
                var pairs = projectEmployees.SelectMany((emp1, i) => projectEmployees.Skip(i + 1).Select(emp2 => 
                {
                    var overlapStart = emp1.DateFrom > emp2.DateFrom ? emp1.DateFrom : emp2.DateFrom;
                    var overlapEnd = emp1.DateTo < emp2.DateTo ? emp1.DateTo : emp2.DateTo;

                    if (overlapStart <= overlapEnd)
                    {
                        return new EmployeePairDto
                        {
                            EmpId1 = Math.Min(emp1.EmpId, emp2.EmpId),
                            EmpId2 = Math.Max(emp1.EmpId, emp2.EmpId),
                            ProjectId = group.Key,
                            DaysWorked = (overlapEnd - overlapStart).Days + 1
                        };
                    }

                    return null;

                }).Where(p => p != null)).ToList();

                // If no pairs exist, log and return empty
                if (!pairs.Any())
                {
                    _logger.LogWarning("No overlapping employee pairs found for ProjectId {ProjectId}.", group.Key);

                    return Enumerable.Empty<EmployeePairDto>();
                }

                // Safe Max calculation with nullable int to avoid "Sequence contains no elements"
                var maxDays = pairs.Select(p => (int?)p!.DaysWorked).Max() ?? 0;

                // Return all pairs that have the maximum days worked
                return pairs.Where(p => p!.DaysWorked == maxDays);
            }).ToList();

            return results!;
        }
    }
}
