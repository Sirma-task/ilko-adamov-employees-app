using EmployeesApp.Application.Interfaces;
using EmployeesApp.Application.Services;
using EmployeesApp.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeesApp.UnitTests
{
    public class EmployeePairServiceTests
    {
        private readonly Mock<IEmployeeProjectRepository> _repoMock = new();
        private readonly Mock<ILogger<EmployeePairService>> _loggerMock = new();

        [Fact]
        public async Task FindLongestWorkingPairsAsync_ReturnsCorrectPairs()
        {
            var projects = new List<EmployeeProject>
            {
                new EmployeeProject { EmpId = 1, ProjectId = 100, DateFrom = new DateTime(2023,1,1), DateTo = new DateTime(2023,1,10) },
                new EmployeeProject { EmpId = 2, ProjectId = 100, DateFrom = new DateTime(2023,1,5), DateTo = new DateTime(2023,1,15) },
                new EmployeeProject { EmpId = 3, ProjectId = 100, DateFrom = new DateTime(2023,2,1), DateTo = new DateTime(2023,2,5) },
                new EmployeeProject { EmpId = 4, ProjectId = 101, DateFrom = new DateTime(2023,1,1), DateTo = new DateTime(2023,1,3) },
                new EmployeeProject { EmpId = 5, ProjectId = 101, DateFrom = new DateTime(2023,1,2), DateTo = new DateTime(2023,1,4) }
            };

            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(projects);

            var service = new EmployeePairService(_repoMock.Object, _loggerMock.Object);

            var result = await service.FindLongestWorkingPairsAsync();

            Assert.Equal(2, result.Count);

            var project100Pair = result.FirstOrDefault(r => r.ProjectId == 100);

            Assert.Equal(1, project100Pair!.EmpId1);

            Assert.Equal(2, project100Pair.EmpId2);

            Assert.Equal(6, project100Pair.DaysWorked); // overlap Jan 5-10 inclusive

            var project101Pair = result.FirstOrDefault(r => r.ProjectId == 101);

            Assert.Equal(4, project101Pair!.EmpId1);

            Assert.Equal(5, project101Pair.EmpId2);

            Assert.Equal(2, project101Pair.DaysWorked); // overlap Jan 2-3 inclusive
        }

        [Fact]
        public async Task FindLongestWorkingPairsAsync_NoOverlap_LogsWarning()
        {
            var projects = new List<EmployeeProject>
            {
                new EmployeeProject { EmpId = 1, ProjectId = 100, DateFrom = new DateTime(2023,1,1), DateTo = new DateTime(2023,1,2) },
                new EmployeeProject { EmpId = 2, ProjectId = 100, DateFrom = new DateTime(2023,1,3), DateTo = new DateTime(2023,1,4) }
            };

            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(projects);

            var service = new EmployeePairService(_repoMock.Object, _loggerMock.Object);

            var result = await service.FindLongestWorkingPairsAsync();

            Assert.Empty(result);

            _loggerMock.Verify(l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                (Func<It.IsAnyType, Exception, string>)It.IsAny<object>()),
                Times.Once);
        }
    }
}
