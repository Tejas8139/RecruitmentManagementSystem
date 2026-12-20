using RMS.Application.DTOs.Jobs;

namespace RMS.Application.Interfaces.Services;

public interface IJobService
{
    Task<JobResponse> CreateJobAsync(CreateJobRequest request, string recruiterId, CancellationToken cancellationToken = default);
}