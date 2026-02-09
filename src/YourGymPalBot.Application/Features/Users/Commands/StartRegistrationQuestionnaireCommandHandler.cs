using MediatR;
using YourGymPalBot.Core.Interfaces;

namespace YourGymPalBot.Application.Features.Users.Commands;

public class StartRegistrationQuestionnaireCommandHandler
    : IRequestHandler<StartRegistrationQuestionnaireCommand, StartRegistrationQuestionnaireResponse>
{
    private readonly IDialogManager _dialogManager;
    private readonly IUserRepository _userRepository;

    public StartRegistrationQuestionnaireCommandHandler(
        IDialogManager dialogManager,
        IUserRepository userRepository)
    {
        _dialogManager = dialogManager;
        _userRepository = userRepository;
    }

    public async Task<StartRegistrationQuestionnaireResponse> Handle(
        StartRegistrationQuestionnaireCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken);
        if (user == null)
        {
            return new StartRegistrationQuestionnaireResponse
            {
                Success = false,
                Message = "Пользователь не найден"
            };
        }

        // Начинаем анкету
        await _dialogManager.SetStateAsync(
            request.UserId,
            "registration_questionnaire",
            "ask_experience_level",
            cancellationToken);

        return new StartRegistrationQuestionnaireResponse
        {
            Success = true,
            Message = "Давайте создадим ваш профиль! 🏋️\n\nЭто займет всего 2 минуты, но поможет мне создать идеальную программу тренировок для вас.",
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