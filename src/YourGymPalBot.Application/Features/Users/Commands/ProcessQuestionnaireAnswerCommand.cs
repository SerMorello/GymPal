using MediatR;

namespace YourGymPalBot.Application.Features.Users.Commands;

// 👇 ЭТО КОМАНДА (то, что отправляем)
public record ProcessQuestionnaireAnswerCommand : IRequest<ProcessQuestionnaireAnswerResponse>
{
    public long UserId { get; init; }
    public long TelegramChatId { get; init; }
    public string Answer { get; init; } = string.Empty;
}

// 👇 ЭТО ОТВЕТ (то, что получаем от Handler)
public record ProcessQuestionnaireAnswerResponse
{
    public bool Success { get; init; }
    public string? Message { get; init; }
    public bool IsCompleted { get; init; }
    public string? NextQuestion { get; init; }
    public List<string>? Options { get; init; }
    public string? ErrorMessage { get; init; }
}