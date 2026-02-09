using MediatR;
using YourGymPalBot.Core.Entities;
using YourGymPalBot.Core.Enums;
using YourGymPalBot.Core.Interfaces;

namespace YourGymPalBot.Application.Features.Users.Commands;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateUserCommandHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CreateUserResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Проверяем, существует ли пользователь
        var existingUser = await _userRepository.GetByTelegramIdAsync(request.TelegramId, cancellationToken);

        if (existingUser != null)
        {
            // Обновляем последнюю активность существующего пользователя
            existingUser.UpdateLastActive();
            await _userRepository.UpdateAsync(existingUser, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new CreateUserResponse
            {
                Id = existingUser.Id,
                TelegramId = existingUser.TelegramId,
                FirstName = existingUser.FirstName,
                IsNewUser = false
            };
        }

        // Создаем нового пользователя
        var user = new User
        {
            TelegramId = request.TelegramId,
            Username = request.Username,
            FirstName = request.FirstName,
            LastName = request.LastName,
            LanguageCode = request.LanguageCode,
            RegistrationMethod = request.RegistrationMethod,
            IsVerified = request.RegistrationMethod == RegistrationMethod.Telegram,
            LastActive = DateTime.UtcNow
        };

        var createdUser = await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateUserResponse
        {
            Id = createdUser.Id,
            TelegramId = createdUser.TelegramId,
            FirstName = createdUser.FirstName,
            IsNewUser = true
        };
    }
}