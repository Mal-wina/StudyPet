using BasicStudyPet.DAL.Repositories;
using BasicStudyPet.DTOs;
using BasicStudyPet.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.Models;

namespace BasicStudyPet.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AchievementsController : ControllerBase
{
    private readonly IAchievementRepository _achievementRepository;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<AchievementsController> _logger;

    public AchievementsController(
        IAchievementRepository achievementRepository,
        UserManager<User> userManager,
        ILogger<AchievementsController> logger)
    {
        _achievementRepository = achievementRepository;
        _userManager = userManager;
        _logger = logger;
    }

    
    [HttpGet]
    public async Task<IActionResult> GetAchievements(
        [FromQuery] string? searchString,
        [FromQuery] List<AchievementType>? achievementTypes,
        [FromQuery] string? status)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Unauthorized();

        var allAchievements = await _achievementRepository.GetAllAsync();
        if (allAchievements == null)
        {
            _logger.LogWarning("[AchievementsController] Could not load achievements for user with userId {UserId}", userId);
            allAchievements = new List<Achievement>();
        }

        var unlockedIds = await _achievementRepository.GetUnlockedAchievementIdsAsync(userId);
        if (unlockedIds == null)
        {
            _logger.LogWarning("[AchievementsController] Could not load unlocked achievements for user with userId {UserId}", userId);
            unlockedIds = new List<int>();
        }

        var achievements = allAchievements.Select(a => new AchievementDto
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            AchievementType = a.AchievementType,
            TargetValue = a.TargetValue,
            ImgUrl = a.ImgUrl,
            IsUnlocked = unlockedIds.Contains(a.Id)
        });

        if (!string.IsNullOrWhiteSpace(searchString))
        {
            achievements = achievements
                .Where(a => a.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase));
        }

        if (achievementTypes != null && achievementTypes.Any())
        {
            achievements = achievements
                .Where(a => achievementTypes.Contains(a.AchievementType));
        }

        if (status == "Unlocked")
        {
            achievements = achievements.Where(a => a.IsUnlocked);
        }

        if (status == "Locked")
        {
            achievements = achievements.Where(a => !a.IsUnlocked);
        }

        achievements = achievements
            .OrderByDescending(a => a.IsUnlocked)
            .ThenBy(a => a.Id);

        return Ok(achievements.ToList());
    }
}