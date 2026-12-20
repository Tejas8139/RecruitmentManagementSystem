namespace RMS.Domain.Entities;

public class Department
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    private Department()
    {
    }

    public Department(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Department name is required.",nameof(name));

        Id = Guid.NewGuid();
        Name = name.Trim();
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Department name is required.",nameof(newName));

        Name = newName.Trim();
    }
}