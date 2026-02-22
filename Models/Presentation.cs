namespace task6.Models;
using SurrealDb.Net.Models;

public class Presentation : Record
{
    public string? PId { get; set; }
    public string? User { get; set; }
    public string? Title { get; set; }
    public List<TextElement> TextElements { get; set; } = new List<TextElement>();
    public DateTime CreatedAt { get; set; }
    public int Slides { get; set; } = 1;
}