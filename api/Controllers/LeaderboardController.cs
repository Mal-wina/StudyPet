using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.ViewModels;
using BasicStudyPet.Models;
using BasicStudyPet.DAL.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace BasicStudyPet.Controllers;

[Authorize]
public class LeaderboardController : Controller
{
    private readonly ILeaderboardRepository _leaderboardRepository;
    private readonly ILogger<LeaderboardController> _logger;
    public LeaderboardController(ILeaderboardRepository leaderboardRepository, ILogger<LeaderboardController> logger)
    {
        _leaderboardRepository = leaderboardRepository;
        _logger = logger;
    }

    public async Task<IActionResult> Index(int page = 1)
    {
        if (page < 1)
        {
            page = 1;
        }

        int pageSize = 8;


        var count = await _leaderboardRepository.CountStudentPetsAsync();
        if (count == null)
        {
            _logger.LogWarning("[LeaderboardController] Could not count student pets");
        }

        int totalPets = count ?? 0;

        var pets = await _leaderboardRepository.GetStudentPetsPageAsync(page, pageSize);
        if (pets == null)
        {
            _logger.LogWarning("[LeaderboardController] Could not load leaderboard page {Page}", page);
            pets = new List<Pet>();
        }

        var model = new LeaderboardViewModel
        {
            Pets = pets,
            CurrentPage = page,
            HasNextPage = totalPets > page * pageSize,
            TotalPages = (int)Math.Ceiling((double)totalPets / pageSize)
        };

        return View(model);
    }
}