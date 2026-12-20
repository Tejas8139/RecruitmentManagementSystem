using RMS.Domain.Enums;

namespace RMS.Application.DTOs.Jobs;

public class JobResponse
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public Guid DepartmentId { get; set; }

    public JobStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}