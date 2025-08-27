using EmployeesApp.Application.Exceptions;
using EmployeesApp.Infrastructure.Parser;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeesApp.UnitTests
{
    public class CsvEmployeeProjectParserTests
    {
        private readonly CsvEmployeeProjectParser _parser;

        public CsvEmployeeProjectParserTests()
        {
            var loggerMock = new Mock<ILogger<CsvEmployeeProjectParser>>();
            _parser = new CsvEmployeeProjectParser(loggerMock.Object);
        }

        [Theory]
        [InlineData("1,101,2023-01-01,2023-06-30", 1, 101)]
        [InlineData("2,102,2023-01-01,NULL", 2, 102)]
        public void Parse_ValidLine_ReturnsEmployeeProject(string line, int expectedEmpId, int expectedProjectId)
        {
            var result = _parser.Parse(line);

            Assert.NotNull(result);

            Assert.Equal(expectedEmpId, result.EmpId);

            Assert.Equal(expectedProjectId, result.ProjectId);

            Assert.True(result.DateFrom <= result.DateTo);
        }

        [Theory]
        [InlineData("abc,101,2023-01-01,2023-06-30")] // Invalid EmpId
        [InlineData("1,xyz,2023-01-01,2023-06-30")]  // Invalid ProjectId
        [InlineData("1,101,invalid,2023-06-30")]    // Invalid DateFrom
        [InlineData("1,101,2023-01-01,invalid")]    // Invalid DateTo
        [InlineData("1,101,2023-06-01,2023-01-01")] // DateFrom > DateTo
        [InlineData("1,101,2023-01-01")]            // Less than 4 columns
        public void Parse_InvalidLine_ThrowsInvalidCsvFormatException(string line)
        {
            Assert.Throws<InvalidCsvFormatException>(() => _parser.Parse(line));
        }
    }
}