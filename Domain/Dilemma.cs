using System.Text.Json.Serialization;
namespace Domain;

class Dilemma
{
    [JsonPropertyName("dilemma")]
    public List<string> dilemmaList { get; set; } = new List<string>();
    public Score score { get; set; }
    public string accepted { get; private set; }
    public bool isAccepted { get; private set; } = false;

    public Dilemma(List<string> dilemmaList, string accepted, Score score)
    {
        this.dilemmaList = dilemmaList;
        this.score = score;
        this.accepted = accepted;
    }

    public void AcceptDilemma() { isAccepted = true; }
}
