namespace ResumeBuilder.Domain.Entities;

public class Skill
{
    public Guid Id { get; set; }
    public Guid ResumeId { get; set; }
    public string Name { get; set; } = string.Empty;

    public Resume Resume { get; set; } = null!;
}