namespace Data;
using System.Text.Json;
using Domain;

public class JsonManager {
    public string FILE_NAME;
    public JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

    public JsonManager (string fileName) {
        this.FILE_NAME = fileName;
    }

    public void SaveToFile (List<Save> SaveList) {
        string jsonString = JsonSerializer.Serialize(SaveList);
        File.WriteAllText(FILE_NAME, jsonString);
    }

        public List<Save> OpenFromFile(List<Save> SaveList) {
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
            return SaveList;
        }
}