namespace Domain;
using System.Text.Json;
using Data;

static class SaveManager {
    static public List<Save> SaveList { get; set; } = new();
    static public Save CurrentSave { get; set; } = new();

    static JsonManager SaveJsonManager = new JsonManager("./Data/jsonfiles/save.json");

    static public void CreateSaveList() {
        SaveList = SaveJsonManager.OpenFromFile(SaveList);
    }

    static public void AddSave(Player player, int daysLeft, List<string> acceptedDilemmas) {
        CurrentSave.player = player;
        CurrentSave.daysLeft = daysLeft;
        CurrentSave.acceptedDilemmas = acceptedDilemmas;
        CurrentSave.date = DateTime.Now;

        SaveJsonManager.SaveToFile(SaveManager.SaveList);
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