namespace Domain;

public class Save {
    public string saveName { get; set; }
    public Player player { get; set; } 
    public int daysLeft { get; set; }
    public List<string> acceptedDilemmas {get ; set;}
    public DateTime date { get; set; }

    public Save() {}

    public Save (string saveName, Player player, int daysLeft, List<string> acceptedDilemmas, DateTime date) {
        this.saveName = saveName;
        this.player = player;
        this.daysLeft = daysLeft;
        this.acceptedDilemmas = new List<string>(acceptedDilemmas);
        this.date = date;
    }

    public override string ToString() {
        return $"Save name: {saveName}, Player: {player.Name}, Score: {player.Score}, Days Left: {daysLeft}, Last played: {date.ToString("dd/MM/yyyy")}";
    }
}