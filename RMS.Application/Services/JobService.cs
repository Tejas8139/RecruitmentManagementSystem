using RMS.Application.DTOs.Jobs;
using RMS.Application.Interfaces.Repositories;
using RMS.Application.Interfaces.Services;
using RMS.Domain.Entities;

namespace RMS.Application.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;

    public JobService(IJobRepository jobRepository)
    {
        _jobRepository = jobRepository;
    }

    public async Task<JobResponse> CreateJobAsync(CreateJobRequest request,string recruiterId,CancellationToken cancellationToken = default)
    {
        // Step 1: Validate the request object
        ArgumentNullException.ThrowIfNull(request);

        // Step 2: Create the domain entity
        var job = new JobOpening(request.Title,request.Description,request.DepartmentId,recruiterId);

        // Step 3: Persist the job
        await _jobRepository.AddAsync(job,cancellationToken);

        // Step 4: Map the entity to a response DTO
        var response = new JobResponse
        {
            Id = job.Id,
            Title = job.Title,
            Description = job.Description,
            DepartmentId = job.DepartmentId,
            Status = job.Status,
            CreatedAtUtc = job.CreatedAtUtc
        };

        // Step 5: Return the response
        return response;
    }
}