namespace YourGymPalBot.Core.Models;

public class DialogState
{
    public long UserId { get; set; }
    public string CurrentDialog { get; set; } = string.Empty;
    public string CurrentStep { get; set; } = string.Empty;
    public Dictionary<string, object> Data { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public T? GetData<T>(string key)
    {
        if (Data.TryGetValue(key, out var value) && value is T typedValue)
            return typedValue;
        return default;
    }

    public void SetData(string key, object value)
    {
        Data[key] = value;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ClearData()
    {
        Data.Clear();
        UpdatedAt = DateTime.UtcNow;
    }
}