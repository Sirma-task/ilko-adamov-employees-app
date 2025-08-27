using EmployeesApp.Application.Interfaces;
using EmployeesApp.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EmployeesApp.Infrastructure.Repositories
{
    public class EmployeeProjectRepository : IEmployeeProjectRepository
    {
        private readonly List<EmployeeProject> _projects = new();
        private readonly ILogger<EmployeeProjectRepository> _logger;
        private readonly ICsvEmployeeProjectParser _parser;

        public EmployeeProjectRepository(
            ILogger<EmployeeProjectRepository> logger,
            ICsvEmployeeProjectParser parser)
        {
            _logger = logger;
            _parser = parser;
        }

        public Task<IEnumerable<EmployeeProject>> GetAllAsync()
        {
            return Task.FromResult(_projects.AsEnumerable());
        }

        public async Task LoadFromFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                _logger.LogError("CSV file not found: {FilePath}", filePath);

                throw new FileNotFoundException("CSV file not found", filePath);
            }

            _projects.Clear();

            using var reader = new StreamReader(filePath);

            string? header = await reader.ReadLineAsync(); // skip header

            string? line;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var project = _parser.Parse(line);

                _projects.Add(project);
            }
        }
    }
}
