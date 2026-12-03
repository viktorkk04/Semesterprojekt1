namespace Data;
using System.Text.Json;
using Domain;

public class JsonManager<T> {
    public string FILE_NAME;
    public JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

    public JsonManager (string fileName) {
        this.FILE_NAME = fileName;
    }

    public void SaveToFile (List<T> list) {
        string jsonString = JsonSerializer.Serialize(list, options);
        File.WriteAllText(FILE_NAME, jsonString);
    }

    public List<T> OpenFromFile(List<T> list) {
        string jsonString = File.Exists(FILE_NAME)
            ? File.ReadAllText(FILE_NAME)
            : "[]";

            // Deserialize or create an empty list
            if (string.IsNullOrWhiteSpace(jsonString))
            {
                list = new List<T>();
            }
            else
            {
                list = JsonSerializer.Deserialize<List<T>>(jsonString)
                    ?? new();
            }
        return list;
    }
}