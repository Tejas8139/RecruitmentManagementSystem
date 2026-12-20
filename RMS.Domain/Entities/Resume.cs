namespace RMS.Domain.Entities;

public class Resume
{
    public Guid Id { get; private set; }

    public Guid JobApplicationId { get; private set; }

    public string FileName { get; private set; } = string.Empty;

    public string StorageKey { get; private set; } = string.Empty;

    public DateTime UploadedAtUtc { get; private set; }

    private Resume()
    {
    }

    public Resume(Guid jobApplicationId,string fileName,string storageKey)
    {
        if (jobApplicationId == Guid.Empty)
            throw new ArgumentException(
                "Job application is required.");

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException(
                "File name is required.");

        if (string.IsNullOrWhiteSpace(storageKey))
            throw new ArgumentException(
                "Storage key is required.");

        Id = Guid.NewGuid();

        JobApplicationId = jobApplicationId;
        FileName = fileName.Trim();
        StorageKey = storageKey.Trim();

        UploadedAtUtc = DateTime.UtcNow;
    }
}