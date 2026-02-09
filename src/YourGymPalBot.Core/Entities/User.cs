using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using YourGymPalBot.Core.Enums;

namespace YourGymPalBot.Core.Entities;

public class User : BaseEntity
{
    // Telegram данные
    public long TelegramId { get; set; }

    [MaxLength(100)]
    public string? Username { get; set; }

    [Required]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? LastName { get; set; }

    [MaxLength(10)]
    public string? LanguageCode { get; set; }

    // Регистрация и аутентификация
    public RegistrationMethod RegistrationMethod { get; set; } = RegistrationMethod.Telegram;
    public bool IsVerified { get; set; } = false;
    public string? VerificationCode { get; set; }
    public DateTime? VerificationExpires { get; set; }
    public int FailedVerificationAttempts { get; set; } = 0;

    // Профиль пользователя
    public ExperienceLevel? ExperienceLevel { get; set; }
    public string? PrimaryGoal { get; set; }

    [Column(TypeName = "jsonb")]
    public List<string>? SecondaryGoals { get; set; }

    [Column(TypeName = "jsonb")]
    public List<string>? AvailableEquipment { get; set; }

    [Column(TypeName = "jsonb")]
    public List<string>? Injuries { get; set; }

    // Физические параметры
    public int? HeightCm { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal? WeightKg { get; set; }

    public DateOnly? BirthDate { get; set; }
    public Gender? Gender { get; set; }

    [Column(TypeName = "decimal(4,2)")]
    public decimal? BodyFatPercentage { get; set; }

    // Подписка
    public SubscriptionTier SubscriptionTier { get; set; } = SubscriptionTier.Free;
    public DateTime? SubscriptionStartDate { get; set; }
    public DateTime? SubscriptionEndDate { get; set; }
    public bool AutoRenew { get; set; } = true;
    public bool TrialUsed { get; set; } = false;

    // Геймификация
    public int ExperiencePoints { get; set; } = 0;
    public int Level { get; set; } = 1;
    public int StreakDays { get; set; } = 0;
    public DateOnly? LastStreakDate { get; set; }

    // Статистика
    public int TotalWorkouts { get; set; } = 0;
    public int TotalWorkoutMinutes { get; set; } = 0;

    [Column(TypeName = "decimal(12,2)")]
    public decimal TotalVolume { get; set; } = 0;

    // Активность
    public DateTime LastActive { get; set; } = DateTime.UtcNow;

    // Методы
    public void UpdateLastActive() => LastActive = DateTime.UtcNow;

    public void UpdateStreak()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        if (LastStreakDate == null || LastStreakDate.Value.AddDays(1) < today)
        {
            StreakDays = 1;
        }
        else if (LastStreakDate.Value.AddDays(1) == today)
        {
            StreakDays++;
        }

        LastStreakDate = today;
    }

    public bool IsPremium =>
        SubscriptionTier == SubscriptionTier.Premium ||
        SubscriptionTier == SubscriptionTier.Pro;

    public bool HasActiveSubscription =>
        SubscriptionEndDate.HasValue &&
        SubscriptionEndDate.Value > DateTime.UtcNow;
}