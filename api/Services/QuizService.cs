
using Microsoft.AspNetCore.Identity;
using StudyPet.DAL.Repositories;
using StudyPet.Models;

namespace StudyPet.Services;

public class QuizService
{

    private readonly UserManager<User> _userManager;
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
        UserManager<User> userManager,
        ILogger<QuizService> logger,
        IUserRepository userRepository,
        ITaskAttemptLogRepository taskAttemptLogRepository,
        IModuleTaskRepository moduleTaskRepository,
        AchievementService achievementService)
    {
        _userManager = userManager;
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
        if (answers == null || answers.Count == 0)
        {
            TempData["SubmitMessage"] = "Select an answer first.";
            return RedirectToAction("Details", "Module", new { id = moduleId });
        }

        var userId = _userManager.GetUserId(User)!;

        foreach (var answer in answers)
        {
            int taskId = answer.Key;
            int optionId = answer.Value;

            var option = await _moduleTaskRepository.GetOptionWithTaskAsync(taskId, optionId);

            if (option == null)
            {
                _logger.LogError("[ModuleTaskController] Option not found for TaskId {TaskId} and OptionId {OptionId}", taskId, optionId);

                continue;
            }

            if (option.IsCorrect)
            {
                TempData[$"AnswerFeedback_{taskId}"] = "Correct Answer!";
            }
            else
            {
                TempData[$"AnswerFeedback_{taskId}"] = $"Incorrect answer.";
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
                        player.Wallet += difficulty.CoinsGranted;
                        await _questService.RecordProgress(userId, QuestType.CoinsEarned, difficulty.CoinsGranted);
                        if (!await _userRepository.UpdateAsync(player))
                        {
                            _logger.LogError("[ModuleTaskController] Failed to save {Coins} coins for user with userId {UserId} on TaskId {TaskId}", coinsEarned, userId, taskId);
                        }
                    }
                    else
                    {
                        _logger.LogWarning("[ModuleTaskController] Could not reward coins for TaskId {TaskId}, user or difficulty missing", taskId);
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
                _logger.LogError("[ModuleTaskController] Failed to save task attempt for user with userId {UserId} on TaskId {TaskId}", userId, taskId);
            }

            if (option.IsCorrect && !alreadySolved)
            {
                var player = await _userRepository.GetUserByIdAsync(userId);

                if (player != null)
                {
                    _streakService.UpdateStreak(player);
                    if (!await _userRepository.UpdateAsync(player))
                    {
                        _logger.LogError("[ModuleTaskController] Failed to save streak for user with userId {UserId}", userId);
                    }
                }
                else
                {
                    _logger.LogError("[ModuleTaskController] Could not update streak: user not found with userId {UserId}", userId);
                }
                await _questService.RecordProgress(userId, QuestType.CompleteTasks, 1);
            }

            if (isFirstTryCorrect)
            {
                await _questService.RecordProgress(userId, QuestType.FirstTryCorrect, 1);
            }
        }

        if (await IsModuleCompletedAsync(userId, moduleId))
        {
            TempData["ModuleCompleted"] = "You completed the module!";
            await _questService.RecordProgress(userId, QuestType.CompleteModules, 1);
        }
        await _achievementService.CheckAchievementsAsync(userId, AchievementType.TasksCompleted);
        await _achievementService.CheckAchievementsAsync(userId, AchievementType.FirstTryCorrect);
        await _achievementService.CheckAchievementsAsync(userId, AchievementType.ModulesCompleted);

        return RedirectToAction("Details", "Module", new { id = moduleId });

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