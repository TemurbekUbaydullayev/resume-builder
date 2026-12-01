namespace ResumeBuilder.Domain.Entities;

public class Education
{
    public Guid Id { get; set; }
    public Guid ResumeId { get; set; }
    public string Institution { get; set; } = string.Empty;

    public string Degree { get; set; } = string.Empty;

    public string FieldOfStudy { get; set; } = string.Empty;

    public DateOnly StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? Description { get; set; }

    public Resume Resume { get; set; } = null!;
}