using RMS.Domain.Entities;

namespace RMS.Application.Interfaces.Repositories;

public interface IJobRepository
{
    Task AddAsync(JobOpening job,CancellationToken cancellationToken = default);

    Task<JobOpening?> GetByIdAsync(Guid id,CancellationToken cancellationToken = default);
}