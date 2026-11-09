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
        public AchievementsController(IAchievementRepository achievementRepository)
        {
            _achievementRepository = achievementRepository;
        }
        public async Task<IActionResult> Index(string? searchString, List<AchievementType>? achievementTypes, string? status)
        {

            var isAuth = User.Identity?.IsAuthenticated;                 // false = auth cookie isn't being recognised
            var claims = User.Claims.Select(c => $"{c.Type} = {c.Value}").ToList();   // inspect these
            //IQueryable<Achievement> achievements = _context.Achievements;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return Challenge();

            var allAchievements = await _achievementRepository.GetAllAsync() ?? new List<Achievement>();
            var unlockedIds = await _achievementRepository.GetUnlockedAchievementIdsAsync(userId) ?? new List<int>();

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


            return View(achievements.ToList());
        }
    }
}