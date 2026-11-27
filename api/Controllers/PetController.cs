using StudyPet.DAL.Repositories;
using StudyPet.Enums;
using StudyPet.Models;
using StudyPet.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudyPet.DTOs;

namespace StudyPet.Controllers;

[ApiController]
[Route("/api/[controller]")]
[Authorize]
public class PetController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<PetController> _logger;
    private readonly UserManager<User> _userManager;

    private readonly IPetRepository _petRepository;
    private readonly QuestService _questService;
    private readonly AchievementService _achievementService;

    public PetController(
        IUserRepository userRepository,
        UserManager<User> userManager,
        QuestService questService,
        ILogger<PetController> logger,
        IPetRepository petRepository,
        AchievementService achievementService)
    {
        _userRepository = userRepository;
        _logger = logger;
        _userManager = userManager;
        _petRepository = petRepository;
        _questService = questService;
        _achievementService = achievementService;
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrentPet()
    {
        var userId = _userManager.GetUserId(User)!;
        var pet = await _petRepository.GetPetByUserIdAsync(userId);
        if (pet == null)
        {
            _logger.LogInformation(
                "[PetController] No pet found for user {UserId}", userId
            );

            return NotFound("Pet not found.");
        }

        var petDto = new PetDto
        {
            Id = pet.Id,
            Name = pet.Name,
            PetType = pet.PetType,
            WeightGrams = pet.WeightGrams
        };

        return Ok(petDto);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPet(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);
        if (pet == null)
        {
            _logger.LogInformation("[PetController] Pet not found with id {PetId}", id);
            return NotFound("Pet not found.");
        }

        var currentUser = _userManager.GetUserId(User);

        if (currentUser != pet.UserId)
        {
            _logger.LogWarning(
                "[PetController] User {UserId} was forbidden from accessing pet {PetId}", currentUser, id
            );
            return Forbid();
        }

        var petDto = new PetDto
        {
            Id = pet.Id,
            Name = pet.Name,
            PetType = pet.PetType,
            WeightGrams = pet.WeightGrams
        };

        return Ok(petDto);
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] PetDto petDto)
    {
        if (petDto == null)
        {
            return BadRequest("Pet data cannot be null.");
        }

        var userId = _userManager.GetUserId(User)!;
        var user = await _userRepository.GetUserByIdAsync(userId);

        if (user == null)
        {
            _logger.LogError(
                "[PetController] User not found with userId {UserId}", userId
            );

            return NotFound("User not found.");
        }

        var pet = new Pet
        {
            Name = petDto.Name,
            PetType = petDto.PetType,
            WeightGrams = 5,
            UserId = userId,
        };

        var created = await _petRepository.CreateAsync(pet);

        if (!created)
        {
            _logger.LogWarning(
                "[PetController] Failed to create pet for user {UserId}", userId
            );

            return StatusCode(500, "Internal server error");
        }

        _logger.LogInformation(
            "[PetController] Pet created with id {PetId}", pet.Id
        );

        var createdPetDto = new PetDto
        {
            Id = pet.Id,
            Name = pet.Name,
            PetType = pet.PetType,
            WeightGrams = pet.WeightGrams
        };

        return CreatedAtAction(
        nameof(GetPet),
        new { id = pet.Id },
        createdPetDto
        );
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PetDto petDto)
    {

        if (petDto == null)
        {
            return BadRequest("Pet data cannot be null");
        }

        var existingPet = await _petRepository.GetPetByIdAsync(id);

        if (existingPet == null)
        {
            _logger.LogInformation(
                "[PetController] Pet not found with id {PetId}", id
            );

            return NotFound("Pet not found.");
        }

        var currentUser = _userManager.GetUserId(User);

        if (currentUser != existingPet.UserId)
        {
            _logger.LogWarning("[PetController] User with userId {UserId} was forbidden from accessing pet with petId {PetId}", currentUser, id);
            return Forbid();
        }

        existingPet.Name = petDto.Name;

        var updated = await _petRepository.UpdateAsync(existingPet);

        if (!updated)
        {
            _logger.LogWarning(
                "[PetController] Pet update failed for pet {PetId}", id
            );

            return StatusCode(500, "Internal server error.");
        }

        var updatedPetDto = new PetDto
        {
            Id = existingPet.Id,
            Name = existingPet.Name,
            PetType = existingPet.PetType,
            WeightGrams = existingPet.WeightGrams
        };

        _logger.LogInformation(
            "[PetController] Pet {PetId} has been updated by user {UserId}", id, currentUser
        );

        return Ok(updatedPetDto);
    }


    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);

        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found with id {PetId}", id);
            return NotFound("Pet not found");
        }

        var currentUser = _userManager.GetUserId(User);
        if (pet.UserId != currentUser)
        {
            _logger.LogWarning("[PetController] User with userId {UserId} was forbidden from deleting pet with petId {PetId}", currentUser, id);
            return Forbid();
        }

        var deleted = await _petRepository.DeleteAsync(id);

        if (!deleted)
        {
            _logger.LogError(
                "[PetController] Could not delete pet {PetId}", id
            );

            return BadRequest("Pet deletion failed.");
        }

        _logger.LogInformation(
            "[PetController] Deleted pet {PetId}", id
        );

        return NoContent();
    }

    [HttpPost("feed/{petId}")]
    public async Task<IActionResult> FeedPet(int petId)
    {
        var userId = _userManager.GetUserId(User)!;

        var pet = await _petRepository.GetPetByIdAsync(petId);

        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found with id {PetId}", petId);
            return NotFound("Pet not found.");
        }

        if (pet.UserId != userId)
        {
            _logger.LogWarning("[PetController] User with userId {UserId} was forbidden from feeding pet with petId {PetId}", userId, petId);
            return Forbid();
        }

        var result = await _petRepository.FeedPetAsync(petId, 10, 100); //100 gram increases for 10 coins

        switch (result)
        {
            case FeedPetResult.PetNotFound:
                _logger.LogError("[PetController] Pet not found with id {PetId}", petId);
                return NotFound("Pet not found.");

            case FeedPetResult.NotEnoughMoney:
                _logger.LogInformation("[PetController] User with userId {UserId} does not have enough money to feed pet with petId {PetId}", userId, petId);
                return BadRequest(new
                {
                    message = "You don't have enough money."
                });

            case FeedPetResult.Failed:
                _logger.LogError("[PetController] Feeding pet with {PetId} failed for user with userId {UserId}", petId, userId);
                return StatusCode(500, new
                {
                    message = "Something went wrong. Please try again."
                });

            case FeedPetResult.Success:
                await _questService.RecordProgress(userId, QuestType.FeedCount, 1);
                await _questService.RecordProgress(userId, QuestType.CoinsSpent, 10);
                await _achievementService.CheckAchievementsAsync(userId, AchievementType.FeedCount);
                await _achievementService.CheckAchievementsAsync(userId, AchievementType.PetWeight);
                return Ok(new
                {
                    message = "Pet fed successfully."
                });

            default:
                return BadRequest();
        }
    }
}
