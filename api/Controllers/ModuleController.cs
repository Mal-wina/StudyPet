using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BasicStudyPet.DAL.Repositories;

namespace BasicStudyPet.Controllers;

[Authorize]
public class ModuleController : Controller
{
    private readonly IModuleRepository _moduleRepository;
    private readonly ILogger<ModuleController> _logger;

    public ModuleController(IModuleRepository moduleRepository, ILogger<ModuleController> logger)
    {
        _moduleRepository = moduleRepository;
        _logger = logger;
    }


    public async Task<IActionResult> Details(int id)
    {
        var module = await _moduleRepository.GetModuleWithTasksByIdAsync(id);

        if (module == null)
        {
            _logger.LogError("[ModuleController] Module not found");
            return NotFound();
        }

        return View(module);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        var moduleCount = await _moduleRepository.CountAsync();
        if (moduleCount == null || moduleCount >= 12)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(Module module)
    {
        var moduleCount = await _moduleRepository.CountAsync();
        if (moduleCount == null)
        {
            ModelState.AddModelError("", "Something went wrong. Please try again.");
            return View(module);
        }
        if (moduleCount >= 12)
        {
            ModelState.AddModelError("", "The maximum number of modules is 12.");
            return View(module);
        }
        if (!ModelState.IsValid)
        {
            return View(module);
        }

        if (!await _moduleRepository.CreateAsync(module))
        {
            return View(module);
        }

        return RedirectToAction("Details", new { id = module.Id });
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var module = await _moduleRepository.GetModuleByIdAsync(id);

        if (module == null)
        {
            return NotFound();
        }

        return View(module);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(Module module)
    {
        if (!ModelState.IsValid)
        {
            return View(module);
        }

        if (!await _moduleRepository.UpdateAsync(module))
        {
            return View(module);
        }

        return RedirectToAction("Details", new { id = module.Id });
    }


    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var module = await _moduleRepository.GetModuleByIdAsync(id);

        if (module == null)
        {
            return NotFound();
        }

        if (!await _moduleRepository.DeleteAsync(module.Id))
        {
            return NotFound();
        }

        return RedirectToAction("Index", "Home");
    }
}
