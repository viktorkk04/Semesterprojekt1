namespace Domain;
using System.Text.Json.Serialization;

public class Ascii
{
    [JsonPropertyName("art")]
    public List<string> Art { get; set; } = new();
}
