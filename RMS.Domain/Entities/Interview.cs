using RMS.Domain.Enums;
using RMS.Domain.Exceptions;

namespace RMS.Domain.Entities;

public class Interview
{
    public Guid Id { get; private set; }

    public Guid JobApplicationId { get; private set; }

    public DateTime ScheduledAtUtc { get; private set; }

    public InterviewStatus Status { get; private set; }

    private Interview()
    {
    }

    public Interview(Guid jobApplicationId,DateTime scheduledAtUtc)
    {
        if (jobApplicationId == Guid.Empty)
            throw new ArgumentException(
                "Job application is required.");

        if (scheduledAtUtc.Kind != DateTimeKind.Utc)
            throw new ArgumentException(
                "Interview time must be in UTC.");

        if (scheduledAtUtc <= DateTime.UtcNow)
            throw new ArgumentException(
                "Interview must be scheduled in the future.");

        Id = Guid.NewGuid();
        JobApplicationId = jobApplicationId;
        ScheduledAtUtc = scheduledAtUtc;

        Status = InterviewStatus.Scheduled;
    }

    public void Complete()
    {
        if (Status != InterviewStatus.Scheduled)
            throw new DomainException("Only scheduled interviews can be completed.");

        Status = InterviewStatus.Completed;
    }

    public void Cancel()
    {
        if (Status != InterviewStatus.Scheduled)
            throw new DomainException("Only scheduled interviews can be cancelled.");

        Status = InterviewStatus.Cancelled;
    }
}