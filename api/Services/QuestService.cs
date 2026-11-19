using StudyPet.DAL;
using StudyPet.Enums;
using StudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using StudyPet.DAL.Repositories;



namespace StudyPet.Services;

public class QuestService
{
    private readonly ILogger<QuestService> _logger;

    private readonly IQuestRepository _questRepository;

    private readonly IUserRepository _userRepository;

    public QuestService(IQuestRepository questRepository, IUserRepository userRepository, ILogger<QuestService> logger)
    {
        _questRepository = questRepository;
        _userRepository = userRepository;
        _logger = logger;
    }
    public async Task<List<DailyQuest>> GetTodaysDailyQuests()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var daily = await _questRepository.GetDailyQuestsForDateAsync(today);

        if (daily == null)
        {
            _logger.LogWarning("[QuestService] Could not load daily quests for Date {Date}", today);
            return new List<DailyQuest>();
        }

        if (daily.Count == 0)
        {
            var picks = await _questRepository.GetActiveQuestsAsync();

            if (picks == null || !picks.Any())
            {
                _logger.LogWarning("[QuestService] No active quests found, so no daily quests could be created for Date {Date}", today);
                return new List<DailyQuest>();
            }

            daily = picks.OrderBy(_ => Random.Shared.Next()).Take(2)
            .Select(q => new DailyQuest { QuestId = q.Id, Date = today, Quest = q })
            .ToList();

            if (!await _questRepository.AddDailyQuestsAsync(daily))
            {
                _logger.LogError("[QuestService] Failed to save daily quests for Date {Date}", today);
                return new List<DailyQuest>();
            }

            _logger.LogInformation("[QuestService] Created {Count} daily quests for Date {Date}", daily.Count, today);


        }
        return daily;
    }

    public async Task<List<UserQuest>> GetTodaysUserQuests(string userId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var existing = await _questRepository.GetUserQuestsForDateAsync(userId, today);

        if (existing == null)
        {
            _logger.LogWarning("[QuestService] Could not load existing quests for user with userId {UserId}", userId);
            return new List<UserQuest>();

        }

        if (existing.Count != 0)
            return existing;

        var todaysQuests = await GetTodaysDailyQuests();

        if (todaysQuests.Count == 0)
        {
            return new List<UserQuest>();
        }

        var userQuests = todaysQuests.Select(q => new UserQuest
        {
            UserId = userId,
            DailyQuestId = q.Id,
            DailyQuest = q,
            Progress = 0,
            CompletedAt = null,
            ClaimedAt = null

        }).ToList();

        if (!await _questRepository.AddUserQuestsAsync(userQuests))
        {
            _logger.LogError("[QuestService] Failed to save user quests for user with userId {UserId}", userId);
            return new List<UserQuest>();
        }

        _logger.LogInformation("[QuestService] Created {Count} user quests for user with userId {UserId}", userQuests.Count, userId);

        return userQuests;

    }

    public async Task RecordProgress(string userId, QuestType questType, int amount)
    {

        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var updatedQuests = await _questRepository.GetOpenUserQuestsByTypeAsync(userId, questType, today);

        if (updatedQuests == null)
        {
            _logger.LogWarning("[QuestService] Could not load open quests of type {QuestType} for user with userId {UserId}", questType, userId);
            return;
        }

        if (updatedQuests.Count == 0)
        {
            return;
        }

        foreach (var quest in updatedQuests)
        {
            var target = quest.DailyQuest.Quest.TargetValue;
            quest.Progress = Math.Min(quest.Progress + amount, target);

            if (quest.Progress >= target)
            {
                quest.CompletedAt = DateTime.UtcNow;
                _logger.LogInformation("[QuestService] User with userId {UserId} completed quest with userQuestId {UserQuestId}", userId, quest.Id);
            }

        }

        if (!await _questRepository.SaveQuestChangesAsync())
        {
            _logger.LogError("[QuestService] Failed to save quest progress for user with userId {UserId}", userId);
        }
    }

    public async Task<bool> ClaimQuest(string userId, int userQuestId)
    {
        var userQuest = await _questRepository.GetUserQuestAsync(userQuestId, userId);

        if (userQuest == null)
        {
            _logger.LogError("[QuestService] Quest not found with userQuestId {UserQuestId} for user with userId {UserId}", userQuestId, userId);
            return false;

        }
        if (userQuest.CompletedAt == null)
        {
            _logger.LogWarning("[QuestService] User with userId {UserId} tried to claim uncompleted quest with userQuestId {UserQuestId}", userId, userQuestId);
            return false;
        }
        if (userQuest.ClaimedAt != null)
        {
            _logger.LogWarning("[QuestService] User with userId {UserId} tried to claim already claimed quest with userQuestId {UserQuestId}", userId, userQuestId);
            return false;
        }


        var user = await _userRepository.GetUserByIdAsync(userId);
        if (user == null)
        {
            _logger.LogError("[QuestService] User not found with userId {UserId}", userId);
            return false;
        }

        userQuest.ClaimedAt = DateTime.UtcNow;
        user.Wallet += userQuest.DailyQuest.Quest.CoinsGranted;

        if (!await _questRepository.SaveQuestChangesAsync())
        {
            _logger.LogError("[QuestService] Failed to save claim for quest with userQuestId {UserQuestId} for user with userId {UserId}", userQuestId, userId);
            return false;
        }

        _logger.LogInformation("[QuestService] User with userId {UserId} claimed {Coins} coins from quest with userQuestId {UserQuestId}", userId, userQuest.DailyQuest.Quest.CoinsGranted, userQuestId);
        return true;
    }
}