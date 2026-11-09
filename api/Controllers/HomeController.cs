using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.Models;
using BasicStudyPet.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using BasicStudyPet.Services;
using BasicStudyPet.DAL.Repositories;
using System.Security.Cryptography.X509Certificates;
using System.Security.Claims;

namespace BasicStudyPet.Controllers;

[Authorize]
public class HomeController : Controller
{

    private readonly ILogger<HomeController> _logger;
    private readonly IUserRepository _userRepository;
    private readonly ILeaderboardRepository _leaderboardRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly UserManager<User> _userManager;
    private readonly QuestService _questService;

    public HomeController(IUserRepository userRepository, ILeaderboardRepository leaderboardRepository, IModuleRepository moduleRepository, ILogger<HomeController> logger, UserManager<User> userManager, QuestService questService)
    {
        _userRepository = userRepository;
        _leaderboardRepository = leaderboardRepository;
        _moduleRepository = moduleRepository;
        _userManager = userManager;
        _logger = logger;
        _questService = questService;

    }

    public async Task<IActionResult> Index()
    {

        var userId = _userManager.GetUserId(User)!;

        var currentUser = await _userRepository.GetUserWithPetByIdAsync(userId);

        if (currentUser == null)
        {
            _logger.LogError("[HomeController] User not found");
            return NotFound();
        }

        var userQuests = await _questService.GetTodaysUserQuests(userId);


        var model = new DashboardViewModel
        {
            CurrentUser = currentUser,

            CurrentPet = currentUser.Pet,

            TopPets = await _leaderboardRepository.GetStudentPetsPageAsync(1, 4) ?? new List<Pet>(),
            Modules = await _moduleRepository.GetAllAsync() ?? [],
            CompletedModules = 5,
            TotalModules = await _moduleRepository.CountAsync() ?? 0,
            UserQuests = userQuests
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> ClaimQuest(int userQuestId)
    {

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        await _questService.ClaimQuest(userId!, userQuestId);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
