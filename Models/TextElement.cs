namespace task6.Models;

public class TextElement
{
    public int Slide { get; set; }
    public string TId { get; set; } = Guid.NewGuid().ToString();
    public string? Text { get; set; }
    public float X { get; set; }
    public float Y { get; set; }
}
