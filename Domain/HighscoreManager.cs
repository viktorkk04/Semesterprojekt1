namespace Domain;

// Keeps track of the players' scores and sorts them by the best combined score
using System.Text.Json;
using Data;

static class Highscore {
    static public List<Player> players { get; set; } = new();
    /*
    static string fileName = "./Data/jsonfiles/HighscoreTable.json";
    static JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
    */
    static JsonManager<Player> SaveJsonManager = new JsonManager<Player>("./Data/jsonfiles/HighscoreTable.json");

    // Method for filling the 'players' list with the values from the json file
    static void CreateHighscoreList() {
        players = SaveJsonManager.OpenFromFile(players);
    }

    // Method for adding the current player to the json file
    static public void AddPlayer(Player currentPlayer)
    {
        CreateHighscoreList();
        
        // Find a player with the same name
        Player? existingPlayer = players.FirstOrDefault(
            p => p.GetName() == currentPlayer.GetName()
        );
        
        // if the player name already exists in the list
        if (existingPlayer != null)
        {
            // Update the score for that player
            existingPlayer.SetScore(currentPlayer.GetScore());
        }
        else 
        {
            // add the player to the list
            players.Add(currentPlayer);
        }

        SaveJsonManager.SaveToFile(players);
    }

    // Method for displaying the highscore list
    static public void DisplayHighscores() {
        CreateHighscoreList();

        Console.WriteLine("""
         ____   ____ ___  ____  _____ ____
        / ___| / ___/ _ \|  _ \| ____/ ___|
        \___ \| |  | | | | |_) |  _| \___ \
         ___) | |__| |_| |  _ <| |___ ___) |
        |____/ \____\___/|_| \_\_____|____/
        
        """);

        Console.WriteLine(
                $"{"Name",-10}" +
                $"{"Power",10}" +
                $"{"Corruption",15}" +
                $"{"Popularity",15}"
            );
        Console.WriteLine(new string('-', 50));

        foreach (Player player in players) {
            player.DisplayScore();
        }
    }

    
    

}
