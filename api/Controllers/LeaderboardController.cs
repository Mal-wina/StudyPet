using Microsoft.AspNetCore.Mvc;
using StudyPet.Models;
using StudyPet.DTOs;
using StudyPet.DAL.Repositories;
using Microsoft.AspNetCore.Authorization;

namespace StudyPet.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LeaderboardController : ControllerBase
{
    private readonly ILeaderboardRepository _leaderboardRepository;
    private readonly ILogger<LeaderboardController> _logger;
    public LeaderboardController(ILeaderboardRepository leaderboardRepository, ILogger<LeaderboardController> logger)
    {
        _leaderboardRepository = leaderboardRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetLeaderboard([FromQuery] int page = 1)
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

        var entries = pets.Select((pet, index) => new LeaderboardEntryDto
        {
            Rank = (page - 1) * pageSize + index + 1,
            PetName = pet.Name,
            PetType = pet.PetType,
            WeightGrams = pet.WeightGrams,
            OwnerNickname = pet.User.Nickname
        }).ToList();

        return Ok(new LeaderboardPageDto
        {
            Entries = entries,
            CurrentPage = page,
            HasNextPage = totalPets > page * pageSize,
            TotalPages = Math.Max(1, (int)Math.Ceiling((double)totalPets / pageSize))
        });
    }
}