using BasicStudyPet.DAL;
using BasicStudyPet.DAL.Repositories;
using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BasicStudyPet.Controllers
{
    [Authorize]
    public class AchievementsController : Controller
    {

        private readonly IAchievementRepository _achievementRepository;

        private readonly ILogger<AchievementsController> _logger;
        public AchievementsController(IAchievementRepository achievementRepository, ILogger<AchievementsController> logger)
        {
            _achievementRepository = achievementRepository;
            _logger = logger;
        }
        public async Task<IActionResult> Index(string? searchString, List<AchievementType>? achievementTypes, string? status)
        {

            var isAuth = User.Identity?.IsAuthenticated;                 // false = auth cookie isn't being recognised
            var claims = User.Claims.Select(c => $"{c.Type} = {c.Value}").ToList();   // inspect these
            //IQueryable<Achievement> achievements = _context.Achievements;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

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


            var achievements = allAchievements.Select(a => new AchievementViewModel
            {
                Achievement = a,
                IsUnlocked = unlockedIds.Contains(a.Id)
            });

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                achievements = achievements
                .Where(a => a.Achievement.Name.Contains(searchString));
            }

            if (achievementTypes != null && achievementTypes.Any())
            {
                achievements = achievements
                .Where(a => achievementTypes.Contains(a.Achievement.AchievementType));
            }

            if (status == "Unlocked")
            {
                achievements = achievements
                .Where(a => a.IsUnlocked);
            }

            if (status == "Locked")
            {
                achievements = achievements
                .Where(a => !a.IsUnlocked);
            }

            achievements = achievements
            .OrderByDescending(a => a.IsUnlocked)
            .ThenBy(a => a.Achievement.Id);


            return View(achievements.ToList());
        }
    }
}