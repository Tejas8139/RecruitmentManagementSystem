namespace RMS.Application.DTOs.Jobs;

public class CreateJobRequest
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public Guid DepartmentId { get; set; }
}