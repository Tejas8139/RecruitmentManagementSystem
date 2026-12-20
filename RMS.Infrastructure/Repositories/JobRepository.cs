using Microsoft.EntityFrameworkCore;
using RMS.Application.Interfaces.Repositories;
using RMS.Domain.Entities;
using RMS.Infrastructure.Persistence;

namespace RMS.Infrastructure.Repositories;

public class JobRepository : IJobRepository
{
    private readonly ApplicationDbContext _context;

    public JobRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(JobOpening job,CancellationToken cancellationToken = default)
    {
        await _context.JobOpenings.AddAsync(job,cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<JobOpening?> GetByIdAsync(Guid id,CancellationToken cancellationToken = default)
    {
        return await _context.JobOpenings.FirstOrDefaultAsync(x => x.Id == id,cancellationToken);
    }
}