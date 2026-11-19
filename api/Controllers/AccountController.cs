using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BasicStudyPet.ViewModels;
using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace BasicStudyPet.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly ILogger<AccountController> _logger;
    public AccountController(UserManager<User> userManager, ILogger<AccountController> logger, SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register() => View();

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (await _userManager.Users.AnyAsync(u => u.Nickname == model.Nickname))
            {
                _logger.LogInformation("[AccountController] Registration rejected: nickname {Nickname} already taken", model.Nickname);
                ModelState.AddModelError(nameof(model.Nickname), "That nickname is already taken.");
                return View(model);
            }


            var user = new User { Nickname = model.Nickname, UserName = model.Email, Email = model.Email, ProfilePicture = model.ProfilePicture };
            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                _logger.LogInformation("[AccountController] User {UserId} registered", user.Id);
                var roleResult = await _userManager.AddToRoleAsync(user, "User");

                if (!roleResult.Succeeded)
                {
                    _logger.LogError("[AccountController] Failed to add user {UserId} to role 'User': {Errors}",
                    user.Id, string.Join(", ", roleResult.Errors.Select(e => e.Code)));
                }



                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            _logger.LogWarning("[AccountController] Registration failed: {Errors}",
                string.Join(", ", result.Errors.Select(e => e.Code)));


            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        else
        {
            _logger.LogWarning("[AccountController] Registration form invalid");
        }
        return View(model);
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        var model = new LoginViewModel { ReturnUrl = returnUrl };
        return View(model);
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        string targetUrl = !string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)
        ? model.ReturnUrl
        : Url.Action("Index", "Home") ?? "~/";

        if (ModelState.IsValid)
        {
            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                _logger.LogInformation("[AccountController] User with userId {UserId} logged in", user?.Id);
                return Redirect(targetUrl);
            }

            _logger.LogWarning("[AccountController] Login failed");
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        }
        else
        {
            _logger.LogWarning("[AccountController] Login form invalid");
        }


        return View(model);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        var userId = _userManager.GetUserId(User);
        await _signInManager.SignOutAsync();
        _logger.LogInformation("[AccountController] User {UserId} logged out", userId);
        return RedirectToAction("Login", "Account");

    }
}