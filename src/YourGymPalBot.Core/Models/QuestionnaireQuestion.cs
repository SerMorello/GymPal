namespace YourGymPalBot.Core.Models;

public class QuestionnaireQuestion
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public List<string> Options { get; set; } = new();
    public string? NextQuestionId { get; set; }
    public Dictionary<string, string>? ValidationRules { get; set; }
}

public enum QuestionType
{
    Text,
    SingleChoice,
    MultipleChoice,
    Number,
    Date
}