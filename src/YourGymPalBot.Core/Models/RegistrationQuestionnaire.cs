// Создаем статические данные анкеты
using YourGymPalBot.Core.Models;

public static class RegistrationQuestionnaire
{
    public static readonly Dictionary<string, QuestionnaireQuestion> Questions = new()
    {
        ["ask_experience_level"] = new()
        {
            Id = "ask_experience_level",
            Text = "Какой у вас уровень подготовки?",
            Type = QuestionType.SingleChoice,
            Options = new List<string>
            {
                "🥚 Начинающий (0-3 месяца)",
                "🐣 Любитель (3-12 месяцев)",
                "🐓 Продвинутый (1+ год)",
                "🦅 Профессионал (3+ года)"
            },
            NextQuestionId = "ask_goals"
        },

        ["ask_goals"] = new()
        {
            Id = "ask_goals",
            Text = "Какие у вас цели тренировок? (можно выбрать несколько)",
            Type = QuestionType.MultipleChoice,
            Options = new List<string>
            {
                "💪 Набор мышечной массы",
                "🏃 Похудение/сушка",
                "⚡ Увеличение силы",
                "💫 Повышение выносливости",
                "🌈 Общее оздоровление"
            },
            NextQuestionId = "ask_equipment"
        },

        ["ask_equipment"] = new()
        {
            Id = "ask_equipment",
            Text = "Какое оборудование у вас есть?",
            Type = QuestionType.MultipleChoice,
            Options = new List<string>
            {
                "🏠 Домашний спортзал",
                "🏢 Коммерческий зал",
                "🛋️ Только тело/гантели",
                "🚶 Тренажеры кардио",
                "🎒 Уличные тренировки"
            },
            NextQuestionId = "ask_gender"
        },

        ["ask_gender"] = new()
        {
            Id = "ask_gender",
            Text = "Ваш пол?",
            Type = QuestionType.SingleChoice,
            Options = new List<string>
            {
                "👨 Мужской",
                "👩 Женский",
                "🤷 Не указывать"
            },
            NextQuestionId = "ask_age"
        },

        ["ask_age"] = new()
        {
            Id = "ask_age",
            Text = "Сколько вам лет?",
            Type = QuestionType.Number,
            ValidationRules = new Dictionary<string, string>
            {
                ["min"] = "14",
                ["max"] = "100"
            },
            NextQuestionId = null // Последний вопрос
        }
    };

    // Метод для получения следующего вопроса
    public static QuestionnaireQuestion? GetNextQuestion(string currentQuestionId)
    {
        if (Questions.TryGetValue(currentQuestionId, out var question)
            && question.NextQuestionId != null)
        {
            return Questions[question.NextQuestionId];
        }
        return null;
    }

    // Метод для проверки валидности ответа
    public static bool ValidateAnswer(string questionId, string answer)
    {
        if (!Questions.TryGetValue(questionId, out var question))
            return false;

        switch (question.Type)
        {
            case QuestionType.Number:
                if (!int.TryParse(answer, out int number))
                    return false;

                if (question.ValidationRules != null)
                {
                    if (question.ValidationRules.TryGetValue("min", out var minStr)
                        && int.Parse(minStr) > number)
                        return false;

                    if (question.ValidationRules.TryGetValue("max", out var maxStr)
                        && int.Parse(maxStr) < number)
                        return false;
                }
                return true;

            case QuestionType.SingleChoice:
                return question.Options.Contains(answer);

            case QuestionType.MultipleChoice:
                var answers = answer.Split(',');
                return answers.All(a => question.Options.Contains(a.Trim()));

            default:
                return !string.IsNullOrWhiteSpace(answer);
        }
    }
}