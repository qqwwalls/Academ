namespace Academy.Entities;

public class Subject
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
}