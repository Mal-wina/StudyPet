using BasicStudyPet.DAL.Repositories;
using BasicStudyPet.DTOs;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PlayerController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly UserManager<User> _userManager;
    private readonly ILogger<PlayerController> _logger;

    public PlayerController(
        IUserRepository userRepository,
        IModuleRepository moduleRepository,
        UserManager<User> userManager,
        ILogger<PlayerController> logger)
    {
        _userRepository = userRepository;
        _moduleRepository = moduleRepository;
        _userManager = userManager;
        _logger = logger;
    }

    // GET api/player
    [HttpGet]
    public async Task<IActionResult> GetPlayer()
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
            return Unauthorized();

        var user = await _userRepository.GetUserWithPetByIdAsync(userId);
        if (user == null)
        {
            _logger.LogError("[PlayerController] User not found with userId {UserId}", userId);
            return NotFound("User not found.");
        }

        var completedModules = await _moduleRepository.CountCompletedModulesAsync(userId);
        var totalModules = await _moduleRepository.CountAsync();

        if (completedModules == null || totalModules == null)
        {
            _logger.LogWarning("[PlayerController] Could not load module counts for user with userId {UserId}", userId);
        }

        var playerDto = new PlayerDto
        {
            Id = user.Id,
            Nickname = user.Nickname,
            ProfilePicture = user.ProfilePicture,
            Wallet = user.Wallet,
            Streak = user.Streak,
            LongestStreak = user.LongestStreak,
            Pet = user.Pet == null ? null : new PetDto
            {
                Id = user.Pet.Id,
                Name = user.Pet.Name,
                PetType = user.Pet.PetType,
                WeightGrams = user.Pet.WeightGrams
            },
            CompletedModules = completedModules ?? 0,
            TotalModules = totalModules ?? 0
        };

        return Ok(playerDto);
    }
}