using BasicStudyPet.DAL;
using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;


namespace BasicStudyPet.Services;

public class AchievementService
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<AchievementService> _logger;

    public AchievementService(StudyPetDbContext context, ILogger<AchievementService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task CheckAchievementsAsync(string userId, AchievementType type)
    {

        int progress = await GetProgressAsync(userId, type);


        var earnedIds = await _context.UserAchievements
            .Where(ua => ua.UserId == userId)
            .Select(ua => ua.AchievementId)
            .ToListAsync();

        var toAward = await _context.Achievements
            .Where(a => a.AchievementType == type
                     && a.DeletedAt == null
                     && a.TargetValue <= progress
                     && !earnedIds.Contains(a.Id))
            .ToListAsync();

        if (toAward.Count == 0) return;


        foreach (var achievement in toAward)
        {
            _context.UserAchievements.Add(new UserAchievement
            {
                UserId = userId,
                AchievementId = achievement.Id,
                EarnedAt = DateTime.UtcNow
            });
            _logger.LogInformation("[AchievementService] User {UserId} earned '{Name}'",
                userId, achievement.Name);
        }

        await _context.SaveChangesAsync();
    }

    private async Task<int> GetProgressAsync(string userId, AchievementType type)
    {
        switch (type)
        {
            case AchievementType.FeedCount:
                return await _context.FeedingLog
                    .CountAsync(f => f.Pet.UserId == userId);

            case AchievementType.TasksCompleted:
                return await _context.TaskAttemptLog
                    .CountAsync(t => t.UserId == userId && t.IsCorrect);

            case AchievementType.FirstTryCorrect:
                var firstAttempts = await _context.TaskAttemptLog
                    .Where(t => t.UserId == userId)
                    .GroupBy(t => t.ModuleTaskId)
                    .Select(g => g.OrderBy(t => t.CreatedAt).First())
                    .ToListAsync();
                return firstAttempts.Count(t => t.IsCorrect);

            case AchievementType.ModulesCompleted:
                return await _context.Modules
                    .Where(m => m.DeletedAt == null && m.AllTasks.Any() && m.AllTasks.All(t =>
                    _context.TaskAttemptLog.Any(l =>
                    l.ModuleTaskId == t.Id && l.UserId == userId && l.IsCorrect)))
                    .CountAsync();

            case AchievementType.QuestsClaimed:
                return await _context.UserQuests
                    .CountAsync(q => q.UserId == userId && q.ClaimedAt != null);

            case AchievementType.PetWeight:
                var weight = await _context.Pets
                    .Where(p => p.UserId == userId)
                    .Select(p => (int?)p.WeightGrams)
                    .FirstOrDefaultAsync();
                return weight ?? 0;

            case AchievementType.StreakDays:
                var streak = await _context.Users
                    .Where(u => u.Id == userId)
                    .Select(u => (int?)u.Streak)
                    .FirstOrDefaultAsync();
                return streak ?? 0;

            default:
                return 0;
        }
    }

}