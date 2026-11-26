using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using StudyPet.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using StudyPet.Services;
using StudyPet.DAL.Repositories;
using System.Security.Claims;
using StudyPet.DTOs;
using StudyPet.Enums;

namespace StudyPet.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HomeController : ControllerBase
{

    private readonly ILogger<HomeController> _logger;
    private readonly IUserRepository _userRepository;
    private readonly ILeaderboardRepository _leaderboardRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly UserManager<User> _userManager;
    private readonly QuestService _questService;
    private readonly IAchievementRepository _achievementRepository;
    private readonly AchievementService _achievementService;

    public HomeController(IUserRepository userRepository, ILeaderboardRepository leaderboardRepository, IModuleRepository moduleRepository, ILogger<HomeController> logger, UserManager<User> userManager, QuestService questService, IAchievementRepository achievementRepository, AchievementService achievementService)
    {
        _userRepository = userRepository;
        _leaderboardRepository = leaderboardRepository;
        _moduleRepository = moduleRepository;
        _userManager = userManager;
        _logger = logger;
        _questService = questService;
        _achievementRepository = achievementRepository;
        _achievementService = achievementService;

    }


    [HttpGet]
    public async Task<IActionResult> GetDashboard()
    {

        var userId = _userManager.GetUserId(User)!;

        var currentUser = await _userRepository.GetUserWithPetByIdAsync(userId);

        if (currentUser == null)
        {
            _logger.LogError("[HomeController] User not found with userId {UserId}", userId);
            return NotFound("User not found.");
        }

        var userQuests = await _questService.GetTodaysUserQuests(userId);

        var allAchievements = await _achievementRepository.GetAllAsync() ?? new List<Achievement>();
        var unlockedIds = await _achievementRepository.GetUnlockedAchievementIdsAsync(userId) ?? new List<int>();

        var unlockedAchievements = allAchievements
            .Where(a => unlockedIds.Contains(a.Id))
            .Take(2)
            .ToList();

        var completedModules = await _moduleRepository.CountCompletedModulesAsync(userId);

        if (completedModules == null)
        {
            _logger.LogWarning("[HomeController] Could not count completed modules for user with userId {UserId}", userId);
        }

        var topPets =
            await _leaderboardRepository.GetStudentPetsPageAsync(1, 4) ?? new List<Pet>();

        var modules =
            await _moduleRepository.GetAllAsync() ?? new List<Module>();

        var dashboardDto = new DashboardDto
        {
            Nickname = currentUser.Nickname,
            ProfilePicture = currentUser.ProfilePicture,
            Wallet = currentUser.Wallet,
            Streak = currentUser.Streak,

            CurrentPet = currentUser.Pet == null ? null : new PetDto
            {
                Id = currentUser.Pet.Id,
                Name = currentUser.Pet.Name,
                PetType = currentUser.Pet.PetType,
                WeightGrams = currentUser.Pet.WeightGrams
            },

            TopPets = topPets.Select(pet => new PetDto
            {
                Id = pet.Id,
                Name = pet.Name,
                PetType = pet.PetType,
                WeightGrams = pet.WeightGrams
            }).ToList(),

            Modules = modules.Select(module => new ModuleDto
            {
                Id = module.Id,
                Name = module.Name
            }).ToList(),

            CompletedModules = completedModules ?? 0,
            TotalModules = await _moduleRepository.CountAsync() ?? 0,

             UserQuests = userQuests
                .Where(uq => uq != null)
                .Select(uq => new UserQuestDto
                {
                    Id = uq!.Id,
                    Name = uq.DailyQuest.Quest.Name,          
                    Progress = uq.Progress,        
                    TargetValue = uq.DailyQuest.Quest.TargetValue,
                    IconUrl = uq.DailyQuest.Quest.IconUrl,
                    CointsGranted = uq.DailyQuest.Quest.CoinsGranted,
                    CompletedAt = uq.CompletedAt,
                    ClaimedAt = uq.ClaimedAt,
                    Description = uq.DailyQuest.Quest.Description,
                })
                .ToList(),

            UnlockedAchievements = unlockedAchievements.Select(a => new AchievementsDto
            {
                Id = a.Id,
                Name = a.Name
            }).ToList()
        };

        return Ok(dashboardDto);
        }
        

    [HttpPost]
    public async Task<IActionResult> ClaimQuest(int userQuestId)
    {
        var userId = _userManager.GetUserId(User)!;

        if (!await _questService.ClaimQuest(userId, userQuestId))
        {
        _logger.LogWarning("[HomeController] Claiming quest with userQuestId {UserQuestId} failed for user with userId {UserId}", userQuestId, userId);
        return BadRequest(new { message = "Could not claim the quest." });
        }

        _logger.LogInformation("[HomeController] User with userId {UserId} claimed quest with userQuestId {UserQuestId}", userId, userQuestId);
        await _achievementService.CheckAchievementsAsync(userId, AchievementType.QuestsClaimed);
        return Ok(new { message = "Quest claimed." });
    }

}
