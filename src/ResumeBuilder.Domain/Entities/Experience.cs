namespace ResumeBuilder.Domain.Entities;

public class Experience
{
    public Guid Id { get; set; }
    public Guid ResumeId { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Location { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? Description { get; set; }

    public Resume Resume { get; set; } = null!;
}