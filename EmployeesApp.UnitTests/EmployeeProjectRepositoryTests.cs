using EmployeesApp.Application.Interfaces;
using EmployeesApp.Domain.Entities;
using EmployeesApp.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using Moq;

namespace EmployeesApp.UnitTests
{
    public class EmployeeProjectRepositoryTests
    {
        private readonly Mock<ILogger<EmployeeProjectRepository>> _loggerMock = new();

        private readonly Mock<ICsvEmployeeProjectParser> _parserMock = new();

        [Fact]
        public async Task LoadFromFileAsync_FileDoesNotExist_ThrowsFileNotFoundException()
        {
            var repo = new EmployeeProjectRepository(_loggerMock.Object, _parserMock.Object);

            await Assert.ThrowsAsync<FileNotFoundException>(() => repo.LoadFromFileAsync("nonexistent.csv"));
        }

        [Fact]
        public async Task LoadFromFileAsync_ValidLines_AddsProjects()
        {

            var tempFile = Path.GetTempFileName();

            await File.WriteAllTextAsync(tempFile, "EmpId,ProjectId,DateFrom,DateTo\nline1\nline2");

            var project1 = new EmployeeProject { EmpId = 1, ProjectId = 101 };
            var project2 = new EmployeeProject { EmpId = 2, ProjectId = 102 };

            _parserMock.SetupSequence(p => p.Parse(It.IsAny<string>()))
                       .Returns(project1)
                       .Returns(project2);

            var repo = new EmployeeProjectRepository(_loggerMock.Object, _parserMock.Object);

            await repo.LoadFromFileAsync(tempFile);

            var projects = (await repo.GetAllAsync()).ToList();

            Assert.Equal(2, projects.Count);

            Assert.Contains(projects, p => p.EmpId == 1 && p.ProjectId == 101);

            Assert.Contains(projects, p => p.EmpId == 2 && p.ProjectId == 102);

            File.Delete(tempFile);
        }

        [Fact]
        public async Task LoadFromFileAsync_InvalidLine_ThrowsExceptionAndStops()
        {

            var tempFile = Path.GetTempFileName();

            await File.WriteAllTextAsync(tempFile, "EmpId,ProjectId,DateFrom,DateTo\nbadline");

            _parserMock.Setup(p => p.Parse(It.IsAny<string>())).Throws(new Exception("Parse failed"));

            var repo = new EmployeeProjectRepository(_loggerMock.Object, _parserMock.Object);

            await Assert.ThrowsAsync<Exception>(() => repo.LoadFromFileAsync(tempFile));

            var projects = await repo.GetAllAsync();

            Assert.Empty(projects);

            File.Delete(tempFile);
        }

        [Fact]
        public async Task GetAllAsync_ReturnsEmptyList_WhenNoProjectsLoaded()
        {
            var repo = new EmployeeProjectRepository(_loggerMock.Object, _parserMock.Object);

            var projects = await repo.GetAllAsync();

            Assert.NotNull(projects);

            Assert.Empty(projects);
        }
    }
}
