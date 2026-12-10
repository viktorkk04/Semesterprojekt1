namespace Data;
using System.Text.Json;
using Domain;

public class JsonManager {
    private string FILE_NAME;
    private JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };

    public JsonManager (string fileName) {
        this.FILE_NAME = fileName;
    }

    public void SaveToFile<T> (List<T> list) {
        string jsonString = JsonSerializer.Serialize(list, options);
        File.WriteAllText(FILE_NAME, jsonString);
    }

    public List<T> OpenFromFile<T>(List<T> list) {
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

    public Dictionary<TKey, TValue> OpenFromFile<TKey,TValue>(Dictionary<TKey, TValue> dict) {
        string jsonAll = File.ReadAllText(FILE_NAME);
        dict = JsonSerializer.Deserialize<Dictionary<TKey, TValue>>(jsonAll);
        return dict;
    }
}