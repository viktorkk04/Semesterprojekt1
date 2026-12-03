using System.Text.Json;

static class SaveManager {
    static public List<Save> SaveList { get; set; } = new();
    static public Save CurrentSave { get; set; } = new();
    /*
    static string FILE_NAME = "jsonfiles/save.json";
    static JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
    */
    static JsonManager SaveJsonManager = new JsonManager("jsonfiles/save.json");

    static public void CreateSaveList() {
        SaveJsonManager.OpenFromFile(SaveList);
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
        SaveJsonManager.SaveToFile(SaveManager.SaveList);
    }

    static public void RemoveSave(Save save) {
        SaveList.Remove(save);
        
        SaveJsonManager.SaveToFile(SaveManager.SaveList);
    }
}