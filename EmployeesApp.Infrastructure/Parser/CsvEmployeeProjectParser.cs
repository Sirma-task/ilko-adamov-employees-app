using EmployeesApp.Application.Exceptions;
using EmployeesApp.Application.Interfaces;
using EmployeesApp.Domain.Entities;
using EmployeesApp.Infrastructure.Helper;
using Microsoft.Extensions.Logging;

namespace EmployeesApp.Infrastructure.Parser
{
    public class CsvEmployeeProjectParser : ICsvEmployeeProjectParser
    {
        private readonly ILogger<CsvEmployeeProjectParser> _logger;

        public CsvEmployeeProjectParser(ILogger<CsvEmployeeProjectParser> logger)
        {
            _logger = logger;
        }

        public EmployeeProject Parse(string line)
        {
            var parts = line.Split(",", StringSplitOptions.TrimEntries);

            if (parts.Length < 4)
            {
                _logger.LogError($"Line does not contain 4 columns: {line}");

                throw new InvalidCsvFormatException($"Line does not contain 4 columns: {line}");
            }

            if (!int.TryParse(parts[0], out int empId))
            {
                _logger.LogError($"Invalid EmpID: {line}");

                throw new InvalidCsvFormatException($"Invalid EmpID: {line}");
            }

            if (!int.TryParse(parts[1], out int projectId))
            {
                _logger.LogError($"Invalid ProjectID: {line}");

                throw new InvalidCsvFormatException($"Invalid ProjectID: {line}");
            }

            DateTime dateFrom;

            DateTime dateTo;

            try
            {
                dateFrom = Utils.ParseDate(parts[2]);

                dateTo = string.Equals(parts[3], "NULL", StringComparison.OrdinalIgnoreCase) ? DateTime.Today : Utils.ParseDate(parts[3]);

                if (dateFrom > dateTo)
                {
                    _logger.LogError($"DateFrom is later than DateTo: {line}");

                    throw new InvalidCsvFormatException($"DateFrom is later than DateTo: {line}");
                }
            }
            catch (FormatException ex)
            {
                _logger.LogError($"Invalid date format in line: {line}", ex);

                throw new InvalidCsvFormatException($"Invalid date format in line: {line}", ex);
            }

            return new EmployeeProject
            {
                EmpId = empId,
                ProjectId = projectId,
                DateFrom = dateFrom,
                DateTo = dateTo
            };
        }
    }
}
