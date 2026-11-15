using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using BasicStudyPet.Services;
using BasicStudyPet.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using BasicStudyPet.ViewModels;
using BasicStudyPet.DAL.Repositories;
namespace BasicStudyPet.Controllers;

[Authorize]
public class ModuleTaskController : Controller
{
    private readonly ILogger<ModuleTaskController> _logger;
    private readonly AchievementService _achievements;

    private readonly IModuleTaskRepository _moduleTaskRepository;

    private readonly IModuleRepository _moduleRepository;

    private readonly IUserRepository _userRepository;

    private readonly ITaskAttemptLogRepository _taskAttemptsLogRepository;
    private readonly UserManager<User> _userManager;
    private readonly QuestService _questService;
    private readonly StreakService _streakService;

    public ModuleTaskController(IUserRepository userRepository, IModuleRepository moduleRepository, ITaskAttemptLogRepository taskAttemptLogRepository, IModuleTaskRepository moduleTaskRepository, UserManager<User> userManager, ILogger<ModuleTaskController> logger, AchievementService achievements, QuestService questService, StreakService streakService)
    {
        _moduleTaskRepository = moduleTaskRepository;
        _moduleRepository = moduleRepository;
        _taskAttemptsLogRepository = taskAttemptLogRepository;
        _userRepository = userRepository;
        _logger = logger;
        _userManager = userManager;
        _achievements = achievements;
        _questService = questService;
        _streakService = streakService;
    }
    public async Task<IActionResult> Details(int id)
    {
        var task = await _moduleTaskRepository.GetTaskWithOptionsAsync(id);


        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found for TaskId {TaskId}", id);
            return NotFound();
        }
        return View(task);
    }


    [HttpPost]
    public async Task<IActionResult> SubmitAnswer(int moduleId, Dictionary<int, int>? answers)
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
        await _achievements.CheckAchievementsAsync(userId, AchievementType.TasksCompleted);
        await _achievements.CheckAchievementsAsync(userId, AchievementType.FirstTryCorrect);
        await _achievements.CheckAchievementsAsync(userId, AchievementType.ModulesCompleted);

        return RedirectToAction("Details", "Module", new { id = moduleId });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create(int moduleId)
    {
        await PopulateDropdowns();

        var model = new ModuleTaskViewModel
        {
            ModuleId = moduleId
        };

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(ModuleTaskViewModel model)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("[ModuleTaskController] Task creation form invalid for moduleId {ModuleId}", model.ModuleId);
            await PopulateDropdowns();
            return View(model);
        }

        var task = new ModuleTask
        {
            ModuleId = model.ModuleId,
            DifficultyId = model.DifficultyId,
            Question = model.Question,
            SortOrder = model.SortOrder,
            Explanation = model.Explanation
        };

        task.Options.Add(new TaskOption
        {
            Text = model.OptionA,
            IsCorrect = model.CorrectOption == "A"
        });

        task.Options.Add(new TaskOption
        {
            Text = model.OptionB,
            IsCorrect = model.CorrectOption == "B"
        });

        task.Options.Add(new TaskOption
        {
            Text = model.OptionC,
            IsCorrect = model.CorrectOption == "C"
        });

        task.Options.Add(new TaskOption
        {
            Text = model.OptionD,
            IsCorrect = model.CorrectOption == "D"
        });

        if (!await _moduleTaskRepository.CreateAsync(task))
        {
            _logger.LogError("[ModuleTaskController] Failed to create task for moduleId {ModuleId}", model.ModuleId);
            ModelState.AddModelError("", "Failed to create task");
            await PopulateDropdowns();
            return View(model);
        }
        _logger.LogInformation("[ModuleTaskController] Task created with TaskId {TaskId}", task.Id);

        return RedirectToAction("Details", "Module", new { id = task.ModuleId });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var task = await _moduleTaskRepository.GetTaskWithOptionsAsync(id);


        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found for TaskId {TaskId}", id);
            return NotFound();
        }

        var options = task.Options.ToList();
        var model = new ModuleTaskViewModel
        {
            Id = task.Id,
            ModuleId = task.ModuleId,
            DifficultyId = task.DifficultyId,
            Question = task.Question,
            SortOrder = task.SortOrder,
            Explanation = task.Explanation,

            OptionA = options.Count > 0 ? options[0].Text : "",
            OptionB = options.Count > 1 ? options[1].Text : "",
            OptionC = options.Count > 2 ? options[2].Text : "",
            OptionD = options.Count > 3 ? options[3].Text : ""
        };

        if (options.Count > 0 && options[0].IsCorrect)
        {
            model.CorrectOption = "A";
        }
        else if (options.Count > 1 && options[1].IsCorrect)
        {
            model.CorrectOption = "B";
        }
        else if (options.Count > 2 && options[2].IsCorrect)
        {
            model.CorrectOption = "C";
        }
        else if (options.Count > 3 && options[3].IsCorrect)
        {
            model.CorrectOption = "D";
        }

        await PopulateDropdowns();
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Edit(ModuleTaskViewModel model)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("[ModuleTaskController] Task edit form invalid for TaskId {TaskId}", model.Id);
            await PopulateDropdowns();
            return View(model);
        }

        var existing = await _moduleTaskRepository.GetTaskWithOptionsAsync(model.Id);

        if (existing == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found for TaskId {TaskId}", model.Id);
            return NotFound();
        }

        existing.DifficultyId = model.DifficultyId;
        existing.Question = model.Question;
        existing.SortOrder = model.SortOrder;
        existing.Explanation = model.Explanation;

        var options = existing.Options.ToList();

        if (options.Count >= 4)
        {
            options[0].Text = model.OptionA;
            options[0].IsCorrect = model.CorrectOption == "A";

            options[1].Text = model.OptionB;
            options[1].IsCorrect = model.CorrectOption == "B";

            options[2].Text = model.OptionC;
            options[2].IsCorrect = model.CorrectOption == "C";

            options[3].Text = model.OptionD;
            options[3].IsCorrect = model.CorrectOption == "D";
        }
        else
        {
            _logger.LogWarning("[ModuleTaskController] TaskId {TaskId} has fewer than 4 options, option changes were not saved", existing.Id);
        }

        if (!await _moduleTaskRepository.UpdateAsync(existing))
        {
            _logger.LogError("[ModuleTaskController] Failed to update task with TaskId {TaskId}", existing.Id);
            ModelState.AddModelError("", "Failed to update task");
            await PopulateDropdowns();
            return View(model);
        }
        _logger.LogInformation("[ModuleTaskController] Task updated with TaskId {TaskId}", existing.Id);

        return RedirectToAction("Details", "Module", new { id = existing.ModuleId });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _moduleTaskRepository.GetTaskByIdAsync(id);
        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found for TaskId {TaskId}", id);
            return NotFound();
        }
        return View(task);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var task = await _moduleTaskRepository.GetTaskByIdAsync(id);
        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found for TaskId {TaskId}", id);
            return NotFound();
        }

        if (!await _moduleTaskRepository.DeleteModuleTaskAsync(id))
        {
            _logger.LogError("[ModuleTaskController] Deletion failed for task with TaskId {TaskId}", id);
            return BadRequest("Task deletion failed");
        }
        _logger.LogInformation("[ModuleTaskController] Deleted task with TaskId {TaskId}", id);
        return RedirectToAction("Details", "Module", new { id = task.ModuleId });
    }

    private async Task PopulateDropdowns()
    {
        ViewBag.Modules = new SelectList(await _moduleRepository.GetAllAsync() ?? new List<Module>(), "Id", "Name");
        ViewBag.Difficulties = new SelectList(await _moduleRepository.GetAllDifficultiesAsync() ?? new List<Difficulty>(), "Id", "DifficultyLevel");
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
