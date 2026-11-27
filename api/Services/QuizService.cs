
using StudyPet.DAL.Repositories;
using StudyPet.Models;
using StudyPet.DTOs;
using StudyPet.Enums;

namespace StudyPet.Services;

public class QuizService
{

    private readonly QuestService _questService;
    private readonly StreakService _streakService;
    private readonly ILogger<QuizService> _logger;
    private readonly IUserRepository _userRepository;
    private readonly ITaskAttemptLogRepository _taskAttemptsLogRepository;
    private readonly IModuleTaskRepository _moduleTaskRepository;
    private readonly AchievementService _achievementService;


    public QuizService(
        QuestService questService,
        StreakService streakService,
        ILogger<QuizService> logger,
        IUserRepository userRepository,
        ITaskAttemptLogRepository taskAttemptLogRepository,
        IModuleTaskRepository moduleTaskRepository,
        AchievementService achievementService)
    {
        _questService = questService;
        _streakService = streakService;
        _logger = logger;
        _userRepository = userRepository;
        _taskAttemptsLogRepository = taskAttemptLogRepository;
        _moduleTaskRepository = moduleTaskRepository;
        _achievementService = achievementService;
    }



    public async Task<SubmitResultDto> SubmitAnswersAsync(string userId, SubmitAnswersDto dto)
    {

        var result = new SubmitResultDto();
        bool wasCompletedBefore = await IsModuleCompletedAsync(userId, dto.ModuleId);

        foreach (var answer in dto.Answers)
        {
            int taskId = answer.TaskId;
            int optionId = answer.OptionId;

            var option = await _moduleTaskRepository.GetOptionWithTaskAsync(taskId, optionId);

            if (option == null)
            {
                _logger.LogError("[QuizService] Option not found for TaskId {TaskId} and OptionId {OptionId}", taskId, optionId);

                continue;
            }


            bool hasEarlierAttempts = await _taskAttemptsLogRepository.HasEarlierAttemptsAsync(userId, taskId);

            bool alreadySolved = await _taskAttemptsLogRepository.AlreadySolvedAsync(userId, taskId);

            bool isFirstTryCorrect = option.IsCorrect && !hasEarlierAttempts;

            int coinsEarned = 0;

            if (option.IsCorrect)
            {
                if (!alreadySolved)   // only reward the first time the task is solved
                {
                    var player = await _userRepository.GetUserByIdAsync(userId);
                    var difficulty = option.ModuleTask.Difficulty;
                    if (player != null && difficulty != null)
                    {
                        coinsEarned = difficulty.CoinsGranted;
                        player.Wallet += coinsEarned;

                        if (await _userRepository.UpdateAsync(player))
                        {
                            await _questService.RecordProgress(userId, QuestType.CoinsEarned, coinsEarned);
                        }
                        else
                        {
                            _logger.LogError("[QuizService] Failed to save {Coins} coins for user with userId {UserId} on TaskId {TaskId}", coinsEarned, userId, taskId);
                            coinsEarned = 0;
                        }
                    }
                    else
                    {
                        _logger.LogWarning("[QuizService] Could not reward coins for TaskId {TaskId}, user or difficulty missing", taskId);
                    }
                }
            }
            // log the attempt so earlier attempts can be detected next time
            var taskAttempt = new TaskAttemptLog
            {
                UserId = userId,
                ModuleTaskId = taskId,
                TaskOptionId = optionId,
                IsCorrect = option.IsCorrect,
                CoinsEarned = coinsEarned
            };

            if (!await _taskAttemptsLogRepository.CreateAsync(taskAttempt))
            {
                _logger.LogError("[QuizService] Failed to save task attempt for user with userId {UserId} on TaskId {TaskId}", userId, taskId);
            }

            result.Results.Add(new AnswerResultDto
            {
                TaskId = taskId,
                IsCorrect = option.IsCorrect,
                CoinsEarned = coinsEarned,
                AlreadySolved = alreadySolved
            });
            result.TotalCoinsEarned += coinsEarned;

            if (option.IsCorrect && !alreadySolved)
            {
                var player = await _userRepository.GetUserByIdAsync(userId);

                if (player != null)
                {
                    _streakService.UpdateStreak(player);
                    if (!await _userRepository.UpdateAsync(player))
                    {
                        _logger.LogError("[QuizService] Failed to save streak for user with userId {UserId}", userId);
                    }
                }
                else
                {
                    _logger.LogError("[QuizService] Could not update streak: user not found with userId {UserId}", userId);
                }
                await _questService.RecordProgress(userId, QuestType.CompleteTasks, 1);
            }

            if (isFirstTryCorrect)
            {
                await _questService.RecordProgress(userId, QuestType.FirstTryCorrect, 1);
            }
        }

        if (!wasCompletedBefore && await IsModuleCompletedAsync(userId, dto.ModuleId))
        {
            result.ModuleCompleted = true;
            await _questService.RecordProgress(userId, QuestType.CompleteModules, 1);
        }
        await _achievementService.CheckAchievementsAsync(userId, AchievementType.TasksCompleted);
        await _achievementService.CheckAchievementsAsync(userId, AchievementType.FirstTryCorrect);
        await _achievementService.CheckAchievementsAsync(userId, AchievementType.ModulesCompleted);
        await _achievementService.CheckAchievementsAsync(userId, AchievementType.StreakDays);


        var user = await _userRepository.GetUserByIdAsync(userId);
        result.Wallet = user?.Wallet ?? 0;

        return result;

    }

    private async Task<bool> IsModuleCompletedAsync(string userId, int moduleId)
    {
        // all task IDs in the module
        var taskIds = await _moduleTaskRepository.GetAllModuleTaskIdsAsync(moduleId);

        if (taskIds.Count == 0)
            return false;

        // how many of those tasks the user has solved at least once
        var solvedCount = await _taskAttemptsLogRepository.SolvedOnceAsync(userId, taskIds) ?? 0;

        return solvedCount == taskIds.Count;
    }
}