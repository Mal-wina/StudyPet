using Microsoft.AspNetCore.Mvc;
using StudyPet.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using StudyPet.Services;
using StudyPet.DTOs;
using StudyPet.Enums;

namespace StudyPet.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QuestController : ControllerBase
{

    private readonly ILogger<QuestController> _logger;
    private readonly UserManager<User> _userManager;
    private readonly QuestService _questService;
    private readonly AchievementService _achievementService;

    public QuestController(ILogger<QuestController> logger, UserManager<User> userManager, QuestService questService, AchievementService achievementService)
    {
        _userManager = userManager;
        _logger = logger;
        _questService = questService;
        _achievementService = achievementService;

    }


    [HttpGet]
    public async Task<IActionResult> GetDailyQuests()
    {

        var userId = _userManager.GetUserId(User)!;

        var userQuests = await _questService.GetTodaysUserQuests(userId);

        var questDtos = userQuests
        .Select(uq => new UserQuestDto
        {
            Id = uq.Id,
            Name = uq.DailyQuest.Quest.Name,
            Description = uq.DailyQuest.Quest.Description,
            Progress = uq.Progress,
            TargetValue = uq.DailyQuest.Quest.TargetValue,
            IconUrl = uq.DailyQuest.Quest.IconUrl,
            CoinsGranted = uq.DailyQuest.Quest.CoinsGranted,
            CompletedAt = uq.CompletedAt,
            ClaimedAt = uq.ClaimedAt
        })
        .ToList();

        return Ok(questDtos);
    }


    [HttpPost]
    public async Task<IActionResult> ClaimQuest(int userQuestId)
    {
        var userId = _userManager.GetUserId(User)!;

        if (!await _questService.ClaimQuest(userId, userQuestId))
        {
            _logger.LogWarning("[QuestController] Claiming quest with userQuestId {UserQuestId} failed for user with userId {UserId}", userQuestId, userId);
            return BadRequest(new { message = "Could not claim the quest." });
        }

        _logger.LogInformation("[QuestController] User with userId {UserId} claimed quest with userQuestId {UserQuestId}", userId, userQuestId);
        await _achievementService.CheckAchievementsAsync(userId, AchievementType.QuestsClaimed);
        return Ok(new { message = "Quest claimed." });
    }

}
