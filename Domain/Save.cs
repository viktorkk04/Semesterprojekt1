namespace Domain;

public class Save {
    public string saveName { get; private set; }
    public Player player { get; private set; } 
    public int daysLeft { get; private set; }
    public List<string> acceptedDilemmas { get ; private set;}
    public DateTime date { get; private set; }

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