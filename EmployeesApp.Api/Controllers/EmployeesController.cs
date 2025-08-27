using EmployeesApp.Api.Models;
using EmployeesApp.Application.Exceptions;
using EmployeesApp.Application.Interfaces;
using EmployeesApp.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeesApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeProjectRepository _repository;

        private readonly EmployeePairService _pairService;
        
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(IEmployeeProjectRepository repository, EmployeePairService pairService, ILogger<EmployeesController> logger)
        {
            _repository = repository;
            _pairService = pairService;
            _logger = logger;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadCsv([FromForm] FileUploadDto dto)
        {
            if (dto.File == null || dto.File.Length == 0) return BadRequest("No file uploaded");

            var tempPath = Path.GetTempFileName();

            using (var stream = new FileStream(tempPath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            try
            {
                await _repository.LoadFromFileAsync(tempPath);

                var result = await _pairService.FindLongestWorkingPairsAsync();

                return Ok(result);
            }
            catch (InvalidCsvFormatException ex)
            {
                _logger.LogWarning(ex, "CSV validation failed");

                return BadRequest(new { message = ex.Message });
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred");

                return StatusCode(500, new { message = "Unexpected error", detail = ex.Message });
            }
        }
    }
}
