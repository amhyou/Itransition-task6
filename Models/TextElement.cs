namespace task6.Models;
using SurrealDb.Net.Models;

public class TextElement : Record
{
    public string? ItemId { get; set; }
    public string? Text { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
}
