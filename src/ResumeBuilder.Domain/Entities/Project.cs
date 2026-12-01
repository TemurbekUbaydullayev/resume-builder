namespace ResumeBuilder.Domain.Entities;

public class Project
{
    public Guid Id { get; set; }
    public Guid ResumeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ProjectUrl { get; set; }
    public string? Description { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }

    public Resume Resume { get; set; } = null!;
}