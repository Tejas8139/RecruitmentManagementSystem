using Microsoft.AspNetCore.Mvc;
using RMS.Application.DTOs.Jobs;
using RMS.Application.Interfaces.Services;

namespace RMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;
    private readonly IWebHostEnvironment _environment;

    public JobsController(IJobService jobService, IWebHostEnvironment environment)
    {
        _jobService = jobService;
        _environment = environment;
    }

    [HttpPost("dev-test")]
    public async Task<IActionResult> CreateTestJob([FromBody] CreateJobRequest request, CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        var recruiterId = "temporary-recruiter";

        var result = await _jobService.CreateJobAsync(request,recruiterId,cancellationToken);

        return Ok(result);
    }
}