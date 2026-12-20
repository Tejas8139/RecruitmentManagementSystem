using RMS.Domain.Enums;
using RMS.Domain.Exceptions;

namespace RMS.Domain.Entities;

public class JobOpening
{
    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public Guid DepartmentId { get; private set; }

    public string RecruiterId { get; private set; } = string.Empty;

    public JobStatus Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private JobOpening()
    {
    }

    public JobOpening(string title,string description,Guid departmentId,string recruiterId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Job title is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Job description is required.");

        if (departmentId == Guid.Empty)
            throw new ArgumentException("Department is required.");

        if (string.IsNullOrWhiteSpace(recruiterId))
            throw new ArgumentException("Recruiter is required.");

        Id = Guid.NewGuid();

        Title = title.Trim();
        Description = description.Trim();
        DepartmentId = departmentId;
        RecruiterId = recruiterId;

        Status = JobStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Publish()
    {
        if (Status != JobStatus.Draft)
            throw new DomainException("Only draft jobs can be published.");

        Status = JobStatus.Published;
    }

    public void Close()
    {
        if (Status != JobStatus.Published)
            throw new DomainException("Only published jobs can be closed.");

        Status = JobStatus.Closed;
    }
}