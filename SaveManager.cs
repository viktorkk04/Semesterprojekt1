using System.Text.Json;

static class SaveManager {
    static public List<Save> SaveList { get; set; } = new();
    static public Save CurrentSave { get; set; } = new();
    static string FILE_NAME = "jsonfiles/save.json";
    static JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

    static public void CreateSaveList() {
        string jsonString = File.Exists(FILE_NAME)
            ? File.ReadAllText(FILE_NAME)
            : "[]";

            // Deserialize or create an empty list
            if (string.IsNullOrWhiteSpace(jsonString))
            {
                SaveList = new List<Save>();
            }
            else
            {
                SaveList = JsonSerializer.Deserialize<List<Save>>(jsonString)
                    ?? new();
            }
    }

    static public void AddSave(Player player, int daysLeft, List<string> acceptedDilemmas) {
        CurrentSave.player = player;
        CurrentSave.daysLeft = daysLeft;
        CurrentSave.acceptedDilemmas = acceptedDilemmas;
        CurrentSave.date = DateTime.Now;
    }

    static public void AddSave(string saveName, Player player, int daysLeft, List<string> acceptedDilemmas) {
        CurrentSave.saveName = saveName;
        CurrentSave.player = player;
        CurrentSave.daysLeft = daysLeft;
        CurrentSave.acceptedDilemmas = acceptedDilemmas;
        CurrentSave.date = DateTime.Now;

        SaveList.Add(CurrentSave);

        string jsonString = JsonSerializer.Serialize(SaveManager.SaveList);
        File.WriteAllText(FILE_NAME, jsonString);
    }

    static public void RemoveSave(Save save) {
        SaveList.Remove(save);
        
        string jsonString = JsonSerializer.Serialize(SaveManager.SaveList);
        File.WriteAllText(FILE_NAME, jsonString);
    }
}