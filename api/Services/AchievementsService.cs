using StudyPet.DAL;
using StudyPet.Enums;
using StudyPet.Models;
using Microsoft.EntityFrameworkCore;
using StudyPet.DAL.Repositories;



namespace StudyPet.Services;

public class AchievementService
{
    private readonly ILogger<AchievementService> _logger;

    private readonly IAchievementRepository _achievementRepository;

    public AchievementService(IAchievementRepository achievementRepository, ILogger<AchievementService> logger)
    {
        _achievementRepository = achievementRepository;
        _logger = logger;
    }

    public async Task CheckAchievementsAsync(string userId, AchievementType type)
    {

        var progress = await _achievementRepository.GetProgressAsync(userId, type);

        if (progress == null)
        {
            _logger.LogWarning("[AchievementService] Could not get progress of type {AchievementType} for user with userId {UserId}", type, userId);
            return;
        }


        var earnedIds = await _achievementRepository.GetUnlockedAchievementIdsAsync(userId);

        var allAchievements = await _achievementRepository.GetAllAsync();

        if (earnedIds == null || allAchievements == null)
        {
            _logger.LogWarning("[AchievementService] Could not load achievements for user with userId {UserId}", userId);
            return;
        }

        var toAward = allAchievements
            .Where(a => a.AchievementType == type
                     && a.TargetValue <= progress
                     && !earnedIds.Contains(a.Id))
            .ToList();

        if (toAward.Count == 0) return;


        var userAchievements = toAward.Select(a => new UserAchievement
        {
            UserId = userId,
            AchievementId = a.Id,
            EarnedAt = DateTime.UtcNow
        }).ToList();

        if (!await _achievementRepository.AddUserAchievementsAsync(userAchievements))
        {
            _logger.LogError("[AchievementService] Failed to save {Count} achievements for user with userId {UserId}", userAchievements.Count, userId);
            return;
        }

        foreach (var achievement in toAward)
        {
            _logger.LogInformation("[AchievementService] User with userId {UserId} earned achievement {AchievementName}", userId, achievement.Name);
        }
    }
}