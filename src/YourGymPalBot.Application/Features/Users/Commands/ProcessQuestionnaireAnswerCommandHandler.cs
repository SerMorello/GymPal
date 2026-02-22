using MediatR;
using Microsoft.Extensions.Logging;
using YourGymPalBot.Core.Enums;
using YourGymPalBot.Core.Interfaces;
using YourGymPalBot.Core.Models;

namespace YourGymPalBot.Application.Features.Users.Commands;

public class ProcessQuestionnaireAnswerCommandHandler
    : IRequestHandler<ProcessQuestionnaireAnswerCommand, ProcessQuestionnaireAnswerResponse>
{
    private readonly IDialogManager _dialogManager;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProcessQuestionnaireAnswerCommandHandler> _logger;  // 👈 ДОБАВИЛИ

    public ProcessQuestionnaireAnswerCommandHandler(
        IDialogManager dialogManager,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ILogger<ProcessQuestionnaireAnswerCommandHandler> logger)  // 👈 ДОБАВИЛИ
    {
        _dialogManager = dialogManager;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;  // 👈 ДОБАВИЛИ
    }

    public async Task<ProcessQuestionnaireAnswerResponse> Handle(
        ProcessQuestionnaireAnswerCommand request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 1. Получаем текущее состояние диалога
            var state = await _dialogManager.GetStateAsync(request.UserId, cancellationToken);

            if (state?.CurrentDialog != "registration_questionnaire" || state.CurrentStep == null)
            {
                return new ProcessQuestionnaireAnswerResponse
                {
                    Success = false,
                    ErrorMessage = "Нет активной анкеты. Отправьте /start чтобы начать."
                };
            }

            var currentQuestionId = state.CurrentStep;

            // 2. Получаем вопрос из статической анкеты
            if (!RegistrationQuestionnaire.Questions.TryGetValue(currentQuestionId, out var question))
            {
                return new ProcessQuestionnaireAnswerResponse
                {
                    Success = false,
                    ErrorMessage = "Ошибка анкеты. Отправьте /start заново."
                };
            }

            // 3. Валидируем ответ
            if (!RegistrationQuestionnaire.ValidateAnswer(currentQuestionId, request.Answer))
            {
                var validationMessage = question.Type switch
                {
                    QuestionType.Number => "❌ Пожалуйста, введите число",
                    QuestionType.SingleChoice => "❌ Пожалуйста, выберите вариант из списка",
                    QuestionType.MultipleChoice => "❌ Пожалуйста, выберите вариант из списка",
                    _ => "❌ Некорректный ответ"
                };

                return new ProcessQuestionnaireAnswerResponse
                {
                    Success = false,
                    ErrorMessage = validationMessage
                };
            }

            // 4. Сохраняем ответ в состоянии
            await _dialogManager.UpdateStateAsync(request.UserId, s =>
            {
                s.SetData(currentQuestionId, request.Answer);
                s.UpdatedAt = DateTime.UtcNow;

                _logger.LogDebug("💾 Сохранён ответ {Question} = {Answer}",
                    currentQuestionId, request.Answer);
            }, cancellationToken);

            // 5. Определяем следующий вопрос
            var nextQuestion = RegistrationQuestionnaire.GetNextQuestion(currentQuestionId);

            if (nextQuestion == null)
            {
                // АНКЕТА ЗАВЕРШЕНА! 🎉

                _logger.LogInformation("✅ Анкета завершена для пользователя {UserId}", request.UserId);

                // 🔍 ЛОГИРУЕМ ВСЕ СОХРАНЁННЫЕ ОТВЕТЫ
                _logger.LogInformation("=== СОХРАНЁННЫЕ ОТВЕТЫ ===");
                foreach (var kvp in state.Data)
                {
                    _logger.LogInformation("{Key}: {Value}", kvp.Key, kvp.Value);
                }
                _logger.LogInformation("==========================");

                // 1. Получаем пользователя из БД
                var user = await _userRepository.GetByTelegramIdAsync(request.UserId, cancellationToken);
                if (user == null)
                {
                    return new ProcessQuestionnaireAnswerResponse
                    {
                        Success = false,
                        ErrorMessage = "Ошибка: пользователь не найден"
                    };
                }

                // 🔍 ЛОГИРУЕМ ДО МАППИНГА
                _logger.LogInformation("ДО маппинга - User.ExperienceLevel: {Value}", user.ExperienceLevel);
                _logger.LogInformation("ДО маппинга - User.PrimaryGoal: {Value}", user.PrimaryGoal);
                _logger.LogInformation("ДО маппинга - User.AvailableEquipment: {Value}",
                    user.AvailableEquipment?.Count ?? 0);

                int? ageYears = null;

                // 2. Маппим ответы из state.Data в user
                // Уровень подготовки
                if (state.Data.TryGetValue("ask_experience_level", out var expLevel))
                {
                    _logger.LogInformation("🔍 Найден уровень: {ExpLevel}", expLevel);
                    user.ExperienceLevel = expLevel.ToString() switch
                    {
                        "🥚 Начинающий (0-3 месяца)" => ExperienceLevel.Beginner,
                        "🐣 Любитель (3-12 месяцев)" => ExperienceLevel.Intermediate,
                        "🐓 Продвинутый (1+ год)" => ExperienceLevel.Advanced,
                        "🦅 Профессионал (3+ года)" => ExperienceLevel.Professional,
                        _ => ExperienceLevel.Beginner
                    };
                    _logger.LogInformation("✅ Установлен уровень: {Level}", user.ExperienceLevel);
                }
                else
                {
                    _logger.LogWarning("❌ Ключ 'ask_experience_level' не найден в state.Data");
                }

                // Цели (основная и дополнительные)
                if (state.Data.TryGetValue("ask_goals", out var goals))
                {
                    _logger.LogInformation("🔍 Найдены цели: {Goals}", goals);
                    var goalsList = goals.ToString()?.Split(',').Select(g => g.Trim()).ToList() ?? new();
                    if (goalsList.Any())
                    {
                        user.PrimaryGoal = goalsList.First();
                        if (goalsList.Count > 1)
                        {
                            user.SecondaryGoals = goalsList.Skip(1).ToList();
                        }
                    }
                    _logger.LogInformation("✅ Установлена цель: {Goal}", user.PrimaryGoal);
                }
                else
                {
                    _logger.LogWarning("❌ Ключ 'ask_goals' не найден в state.Data");
                }

                // Оборудование
                if (state.Data.TryGetValue("ask_equipment", out var equipment))
                {
                    _logger.LogInformation("🔍 Найдено оборудование: {Equipment}", equipment);
                    user.AvailableEquipment = equipment.ToString()
                        ?.Split(',')
                        .Select(e => e.Trim())
                        .ToList() ?? new();
                    _logger.LogInformation("✅ Установлено оборудование: {Count} позиций",
                        user.AvailableEquipment.Count);
                }
                else
                {
                    _logger.LogWarning("❌ Ключ 'ask_equipment' не найден в state.Data");
                }

                // Пол
                if (state.Data.TryGetValue("ask_gender", out var gender))
                {
                    _logger.LogInformation("🔍 Найден пол: {Gender}", gender);
                    user.Gender = gender.ToString() switch
                    {
                        "👨 Мужской" => Gender.Male,
                        "👩 Женский" => Gender.Female,
                        _ => null
                    };
                    _logger.LogInformation("✅ Установлен пол: {Gender}", user.Gender);
                }
                else
                {
                    _logger.LogWarning("❌ Ключ 'ask_gender' не найден в state.Data");
                }

                // Возраст (конвертируем в дату рождения)
                if (state.Data.TryGetValue("ask_age", out var age) && int.TryParse(age.ToString(), out var ageValue))
                {
                    ageYears = ageValue;
                    user.BirthDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-ageYears.Value));
                    _logger.LogInformation("🔍 Найден возраст: {Age}, дата рождения: {BirthDate}",
                        ageYears, user.BirthDate);
                }
                else
                {
                    _logger.LogWarning("❌ Ключ 'ask_age' не найден или не число в state.Data");
                }

                // 🔍 ЛОГИРУЕМ ПОСЛЕ МАППИНГА
                _logger.LogInformation("ПОСЛЕ маппинга - User.ExperienceLevel: {Value}", user.ExperienceLevel);
                _logger.LogInformation("ПОСЛЕ маппинга - User.PrimaryGoal: {Value}", user.PrimaryGoal);
                _logger.LogInformation("ПОСЛЕ маппинга - User.AvailableEquipment: {Value}",
                    user.AvailableEquipment?.Count ?? 0);

                // 3. Обновляем пользователя в БД
                user.UpdatedAt = DateTime.UtcNow;
                user.LastActive = DateTime.UtcNow;

                await _userRepository.UpdateAsync(user, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // 4. Очищаем состояние диалога
                await _dialogManager.ClearStateAsync(request.UserId, cancellationToken);

                // 5. Формируем красивое финальное сообщение
                var summaryMessage = @"
🎉 **РЕГИСТРАЦИЯ УСПЕШНО ЗАВЕРШЕНА!** 🎉

📋 **Ваш профиль:**

👤 **Уровень подготовки:** " + GetLevelDescription(user.ExperienceLevel) + @"

🎯 **Основная цель:** " + user.PrimaryGoal + @"

";

                if (user.SecondaryGoals != null && user.SecondaryGoals.Any())
                {
                    summaryMessage += "✨ **Дополнительные цели:**\n";
                    foreach (var goal in user.SecondaryGoals)
                    {
                        summaryMessage += $"  • {goal}\n";
                    }
                }

                summaryMessage += @"
🏋️ **Доступное оборудование:**";
                if (user.AvailableEquipment != null && user.AvailableEquipment.Any())
                {
                    foreach (var item in user.AvailableEquipment)
                    {
                        summaryMessage += $"\n  • {item}";
                    }
                }
                else
                {
                    summaryMessage += " не указано";
                }

                summaryMessage += @"

⚧ **Пол:** " + GetGenderDescription(user.Gender) + @"

📅 **Возраст:** " + ageYears + @" лет

---
✅ Всё верно? Теперь я знаю твой уровень подготовки и цели.
🏋️‍♂️ Скоро здесь появится твоя персональная тренировка!

💡 *Чтобы изменить данные, просто отправь /start заново*";

                return new ProcessQuestionnaireAnswerResponse
                {
                    Success = true,
                    IsCompleted = true,
                    Message = summaryMessage
                };
            }
            else
            {
                // ПЕРЕХОДИМ К СЛЕДУЮЩЕМУ ВОПРОСУ
                // 👇 ИСПРАВЛЕНО: обновляем существующее состояние, а не создаём новое
                await _dialogManager.UpdateStateAsync(request.UserId, s =>
                {
                    s.CurrentStep = nextQuestion.Id;
                    s.UpdatedAt = DateTime.UtcNow;
                }, cancellationToken);

                if (nextQuestion.Type == QuestionType.Number)
                {
                    return new ProcessQuestionnaireAnswerResponse
                    {
                        Success = true,
                        IsCompleted = false,
                        NextQuestion = nextQuestion.Text +
                            (nextQuestion.ValidationRules != null
                                ? $" (от {nextQuestion.ValidationRules.GetValueOrDefault("min")} до {nextQuestion.ValidationRules.GetValueOrDefault("max")})"
                                : "")
                    };
                }

                return new ProcessQuestionnaireAnswerResponse
                {
                    Success = true,
                    IsCompleted = false,
                    NextQuestion = nextQuestion.Text,
                    Options = nextQuestion.Options
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Ошибка в ProcessQuestionnaireAnswer");

            return new ProcessQuestionnaireAnswerResponse
            {
                Success = false,
                ErrorMessage = "Произошла внутренняя ошибка. Попробуйте позже."
            };
        }
    }
    private string GetLevelDescription(ExperienceLevel? level)
    {
        return level switch
        {
            ExperienceLevel.Beginner => "🥚 Начинающий",
            ExperienceLevel.Intermediate => "🐣 Любитель",
            ExperienceLevel.Advanced => "🐓 Продвинутый",
            ExperienceLevel.Professional => "🦅 Профессионал",
            _ => "Не указан"
        };
    }

    private string GetGenderDescription(Gender? gender)
    {
        return gender switch
        {
            Gender.Male => "👨 Мужской",
            Gender.Female => "👩 Женский",
            _ => "🤷 Не указан"
        };
    }

}