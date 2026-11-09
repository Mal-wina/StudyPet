using BasicStudyPet.DAL.Repositories;
using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using BasicStudyPet.Services;
using BasicStudyPet.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BasicStudyPet.Controllers;


[Authorize]
public class PetController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<PetController> _logger;
    private readonly UserManager<User> _userManager;

    private readonly IPetRepository _petRepository;
    private readonly QuestService _questservice;

    public PetController(IUserRepository userRepository, UserManager<User> userManager, QuestService questService, ILogger<PetController> logger, IPetRepository petRepository)
    {
        _userRepository = userRepository;
        _logger = logger;
        _userManager = userManager;
        _petRepository = petRepository;
        _questservice = questService;
    }

    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;
        var pet = await _petRepository.GetPetByUserIdAsync(userId);
        if (pet == null)
            return RedirectToAction("Create");
        return RedirectToAction(nameof(Details), new { id = pet.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);
        if (pet == null)
        {
            _logger.LogWarning("[PetController] Pet not found with id {PetId}", id);
            return RedirectToAction("Create");
        }

        var currentUser = _userManager.GetUserId(User);
        if (currentUser != pet.UserId)
        {
            _logger.LogWarning("[PetController] User with userId {UserId} was forbidden from accessing pet with petId {PetId}", currentUser, id);
            return Forbid();
        }
        return View(pet);
    }


    public IActionResult Create()
    {
        return View(new CreatePetViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePetViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("[PetController] Pet creation form invalid");
            return View(vm);
        }

        var userId = _userManager.GetUserId(User)!;
        var user = await _userRepository.GetUserByIdAsync(userId);
        if (user == null)
        {
            _logger.LogError("[PetController] User not found with userId {UserId}", userId);
            return NotFound();

        }

        Pet pet = new Pet
        {
            Name = vm.Name,
            PetType = vm.Type!.Value,
            WeightGrams = 5, //satrting weight for each pet
            //IconUrl = $"/images/{vm.Type}.png",
            UserId = userId,
        };

        bool created = await _petRepository.CreateAsync(pet);
        if (!created)
        {
            _logger.LogWarning("[PetController] Pet creation failed for user {UserId}", userId);
            ModelState.AddModelError(string.Empty, "Could not create your pet. Please try again.");
            return View(vm);
        }
        _logger.LogInformation("[PetController] Pet created with id {PetId}", pet.Id);
        return RedirectToAction(nameof(Details), new { id = pet.Id });
    }

    [HttpGet]

    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);
        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found with id {PetId}", id);
            return NotFound();
        }

        var currentUser = _userManager.GetUserId(User);
        if (currentUser != pet.UserId)
        {
            _logger.LogWarning("[PetController] User with userId {UserId} was forbidden from accessing pet with petId {PetId}", currentUser, id);
            return Forbid();
        }
        return View(pet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string name)
    {

        var petEntity = await _petRepository.GetPetByIdAsync(id);
        if (petEntity == null)
        {
            _logger.LogError("[PetController] Pet not found with id {PetId}", id);
            return NotFound();
        }

        var currentUser = _userManager.GetUserId(User);
        if (currentUser != petEntity.UserId)
        {
            _logger.LogWarning("[PetController] User with userId {UserId} was forbidden from accessing pet with petId {PetId}", currentUser, id);
            return Forbid();
        }

        if (!ModelState.IsValid)
        {

            _logger.LogWarning("[PetController] Update form invalid for pet with petId {PetId}, failed for user with userId {UserId}", id, currentUser);
            return View(petEntity);
        }

        petEntity.Name = name;

        if (!await _petRepository.UpdateAsync(petEntity))
        {
            _logger.LogError("[PetController] Updating pet with petId {PetId} failed", id);
            ModelState.AddModelError(string.Empty, "Could not save your changes. Please try again.");
            return View(petEntity);

        }
        _logger.LogInformation("[PetController] Pet with petId {PetId} renamed by user {UserId}", id, currentUser);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);
        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found with id {PetId}", id);
            return NotFound();
        }
        var currentUser = _userManager.GetUserId(User);
        if (currentUser != pet.UserId)
        {
            _logger.LogWarning("[PetController] User with userId {UserId} was forbidden from accessing pet with petId {PetId}", currentUser, id);
            return Forbid();
        }

        return View(pet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pet = await _petRepository.GetPetByIdAsync(id);

        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found with id {PetId}", id);
            return NotFound();
        }

        var currentUser = _userManager.GetUserId(User);
        if (pet.UserId != currentUser)
        {
            _logger.LogWarning("[PetController] User with userId {UserId} was forbidden from accessing pet with petId {PetId}", currentUser, id);
            return Forbid();
        }

        if (!await _petRepository.DeleteAsync(id))
        {

            _logger.LogError("[PetController] Could not delete pet with petId {PetId}", id);
            return BadRequest("Pet deletion failed");
        }
        _logger.LogInformation("[PetController] Deleted pet with petId {PetId}", id);
        return RedirectToAction("Create", "Pet");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FeedPet(int petId)
    {
        var userId = _userManager.GetUserId(User)!;
        var pet = await _petRepository.GetPetByIdAsync(petId);
        if (pet == null)
        {
            _logger.LogError("[PetController] Pet not found with id {PetId}", petId);
            return NotFound();
        }

        if (pet.UserId != userId)
        {
            _logger.LogWarning("[PetController] User with userId {UserId} was forbidden from accessing pet with petId {PetId}", userId, petId);
            return Forbid();
        }

        var result = await _petRepository.FeedPetAsync(petId, 10, 100); //100 gram increases for 10 coins

        switch (result)
        {
            case FeedPetResult.PetNotFound:
                _logger.LogError("[PetController] Pet not found with id {PetId}", petId);
                return NotFound();
            case FeedPetResult.NotEnoughMoney:
                _logger.LogInformation("[PetController] User with userId {UserId} does not have enough money to feed pet with petId {PetId}", userId, petId);
                TempData["FeedError"] = "You don't have enough money";
                break;
            case FeedPetResult.Failed:
                _logger.LogError("[PetController] Feeding pet with {PetId} failed for user with userId {UserId}", petId, userId);
                TempData["FeedError"] = "Something went wrong. Please try again";
                break;
            case FeedPetResult.Success:
                await _questservice.RecordProgress(userId, QuestType.FeedCount, 1);
                await _questservice.RecordProgress(userId, QuestType.CoinsSpent, 10);
                break;
        }

        return RedirectToAction("Index", "Home"); //satying on home page
    }

}
