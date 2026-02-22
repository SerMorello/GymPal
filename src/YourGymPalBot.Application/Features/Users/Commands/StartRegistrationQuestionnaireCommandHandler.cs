using MediatR;
using YourGymPalBot.Core.Entities;
using YourGymPalBot.Core.Enums;
using YourGymPalBot.Core.Interfaces;

namespace YourGymPalBot.Application.Features.Users.Commands;

public class StartRegistrationQuestionnaireCommandHandler
    : IRequestHandler<StartRegistrationQuestionnaireCommand, StartRegistrationQuestionnaireResponse>
{
    private readonly IDialogManager _dialogManager;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StartRegistrationQuestionnaireCommandHandler(
        IDialogManager dialogManager,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _dialogManager = dialogManager;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<StartRegistrationQuestionnaireResponse> Handle(
        StartRegistrationQuestionnaireCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Ищем пользователя по TelegramId
        var user = await _userRepository.GetByTelegramIdAsync(request.UserId, cancellationToken);

        // 2. Если пользователя нет — создаём!
        if (user == null)
        {
            user = new User
            {
                TelegramId = request.UserId,
                // Минимальные поля для нового пользователя
                FirstName = "User", // Временное имя, потом обновим из анкеты
                RegistrationMethod = RegistrationMethod.Telegram,
                IsVerified = false,
                SubscriptionTier = SubscriptionTier.Free,
                ExperiencePoints = 0,
                Level = 1,
                StreakDays = 0,
                TotalWorkouts = 0,
                TotalWorkoutMinutes = 0,
                TotalVolume = 0,
                LastActive = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            Console.WriteLine($"[✅] Создан новый пользователь: TelegramId={user.TelegramId}, Id={user.Id}");
        }
        else
        {
            // Обновляем время последней активности
            user.UpdateLastActive();
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            Console.WriteLine($"[🔄] Существующий пользователь: TelegramId={user.TelegramId}, Id={user.Id}");
        }

        // 3. Очищаем предыдущее состояние диалога (если было)
        await _dialogManager.ClearStateAsync(request.UserId, cancellationToken);

        // 4. Начинаем новую анкету
        await _dialogManager.SetStateAsync(
            request.UserId,
            "registration_questionnaire",
            "ask_experience_level",
            cancellationToken);

        // 5. Отправляем первый вопрос
        return new StartRegistrationQuestionnaireResponse
        {
            Success = true,
            Message = "🏋️‍♂️ Добро пожаловать в YourGymPalBot!\n\n" +
                     "Давайте создадим ваш профиль. Это займёт всего 2 минуты, " +
                     "но поможет мне создать идеальную программу тренировок специально для вас.\n\n" +
                     "**Какой у вас уровень подготовки?**",
            CurrentQuestion = "Какой у вас уровень подготовки?",
            Options = new List<string>
            {
                "🥚 Начинающий (0-3 месяца)",
                "🐣 Любитель (3-12 месяцев)",
                "🐓 Продвинутый (1+ год)",
                "🦅 Профессионал (3+ года)"
            }
        };
    }
}