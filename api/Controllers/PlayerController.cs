using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using BasicStudyPet.DAL.Repositories;

namespace BasicStudyPet.Controllers;

[Authorize]
public class PlayerController : Controller
{
    private readonly IUserRepository _userRepository;

    private readonly IModuleRepository _moduleRepository;
    private readonly ILogger<PlayerController> _logger;
    private readonly UserManager<User> _userManager;

    public PlayerController(IUserRepository userRepository, IModuleRepository moduleRepository, UserManager<User> userManager, ILogger<PlayerController> logger)
    {
        _userRepository = userRepository;
        _moduleRepository = moduleRepository;
        _userManager = userManager;
        _logger = logger;

    }
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User)!;

        var user = await _userRepository.GetUserWithPetByIdAsync(userId);

        if (user == null)
        {
            _logger.LogError("[PlayerController] User not found with userId {UserId}", userId);
            return NotFound();
        }

        ViewBag.CompletedModules = 5; // testing only
        ViewBag.TotalModules = await _moduleRepository.CountAsync() ?? 0;
        return View(user);
    }
}