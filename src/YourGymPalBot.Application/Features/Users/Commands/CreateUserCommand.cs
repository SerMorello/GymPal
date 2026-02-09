using MediatR;
using YourGymPalBot.Core.Enums;

namespace YourGymPalBot.Application.Features.Users.Commands;

public record CreateUserCommand : IRequest<CreateUserResponse>
{
    public long TelegramId { get; init; }
    public string? Username { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public string? LastName { get; init; }
    public string? LanguageCode { get; init; }
    public RegistrationMethod RegistrationMethod { get; init; } = RegistrationMethod.Telegram;
}

public record CreateUserResponse
{
    public long Id { get; init; }
    public long TelegramId { get; init; }
    public string FirstName { get; init; } = string.Empty;
    public bool IsNewUser { get; init; }
}
