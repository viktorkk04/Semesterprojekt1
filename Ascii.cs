using System.Text.Json.Serialization;

public class AsciiArt
{
    [JsonPropertyName("art")]
    public List<string> Art { get; set; } = new();
}
