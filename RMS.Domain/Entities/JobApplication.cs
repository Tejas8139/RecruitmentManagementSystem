using RMS.Domain.Enums;
using RMS.Domain.Exceptions;

namespace RMS.Domain.Entities;

public class JobApplication
{
    public Guid Id { get; private set; }

    public Guid JobOpeningId { get; private set; }

    public string CandidateId { get; private set; } = string.Empty;

    public ApplicationStatus Status { get; private set; }

    public DateTime AppliedAtUtc { get; private set; }

    private JobApplication()
    {
    }

    public JobApplication(Guid jobOpeningId,string candidateId)
    {
        if (jobOpeningId == Guid.Empty)
            throw new ArgumentException("Job opening is required.");

        if (string.IsNullOrWhiteSpace(candidateId))
            throw new ArgumentException("Candidate is required.");

        Id = Guid.NewGuid();

        JobOpeningId = jobOpeningId;
        CandidateId = candidateId;

        Status = ApplicationStatus.Submitted;
        AppliedAtUtc = DateTime.UtcNow;
    }

    public void Shortlist()
    {
        if (Status != ApplicationStatus.Submitted)
            throw new DomainException("Only submitted applications can be shortlisted.");

        Status = ApplicationStatus.Shortlisted;
    }

    public void ScheduleInterview()
    {
        if (Status != ApplicationStatus.Shortlisted)
            throw new DomainException("Only shortlisted candidates can be interviewed.");

        Status = ApplicationStatus.InterviewScheduled;
    }

    public void Hire()
    {
        if (Status != ApplicationStatus.InterviewScheduled)
            throw new DomainException("Only interviewed candidates can be hired.");

        Status = ApplicationStatus.Hired;
    }

    public void Reject()
    {
        if (Status == ApplicationStatus.Hired ||
            Status == ApplicationStatus.Rejected)
        {
            throw new DomainException("This application cannot be rejected.");
        }

        Status = ApplicationStatus.Rejected;
    }
}