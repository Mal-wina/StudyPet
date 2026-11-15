using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BasicStudyPet.DAL.Repositories;
using SQLitePCL;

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


    public async Task<IActionResult> Index()
    {
        var modules = await _moduleRepository.GetAllAsync();

        if (modules == null)
        {
            _logger.LogWarning("[ModuleController] Failed to get modules");
            return View(new List<Module>());
        }
        return View(modules);
    }

    public async Task<IActionResult> Details(int id)
    {
        var module = await _moduleRepository.GetModuleWithTasksByIdAsync(id);

        if (module == null)
        {
            _logger.LogError("[ModuleController] Module not found with moduleId {ModuleId}", id);
            return NotFound();
        }

        return View(module);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        var moduleCount = await _moduleRepository.CountAsync();


        if (moduleCount == null)
        {

            _logger.LogWarning("[ModuleController] Failed to get moduleCount");
            return RedirectToAction("Index", "Home");
        }

        if (moduleCount >= 12)
        {
            _logger.LogInformation("[ModuleController] Maximum number of modules has been reached");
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
            _logger.LogWarning("[ModuleController] Failed to get moduleCount");
            return View(module);
        }
        if (moduleCount >= 12)
        {
            ModelState.AddModelError("", "The maximum number of modules is 12.");
            _logger.LogWarning("[ModuleController] Maximum number of modules has been reached");
            return View(module);
        }
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("[ModuleController] Module creation form invalid");
            return View(module);
        }

        if (!await _moduleRepository.CreateAsync(module))
        {
            _logger.LogError("[ModuleController] Failed to create module for {ModuleName}", module.Name);
            ModelState.AddModelError("", "Failed to create module");
            return View(module);
        }

        _logger.LogInformation("[ModuleController] Module created with moduleId {ModuleId}", module.Id);

        return RedirectToAction("Details", new { id = module.Id });
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var module = await _moduleRepository.GetModuleByIdAsync(id);

        if (module == null)
        {
            _logger.LogError("[ModuleController] Module not found with moduleId {ModuleId}", id);
            return NotFound();
        }

        return View(module);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(Module module)
    {
        var existing = await _moduleRepository.GetModuleByIdAsync(module.Id);

        if (existing == null)
        {
            _logger.LogError("[ModuleController] Module not found with moduleId {ModuleId}", module.Id);
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("[ModuleController] Module edit form invalid for module with moduleId {ModuleId}", module.Id);
            return View(module);
        }

        existing.Name = module.Name;

        if (!await _moduleRepository.UpdateAsync(existing))
        {
            _logger.LogError("[ModuleController] Failed to edit module with {ModuleName}", module.Name);
            ModelState.AddModelError("", "Failed to edit module");
            return View(module);
        }

        _logger.LogInformation("[ModuleController] Module updated with moduleId {ModuleId}", module.Id);
        return RedirectToAction("Details", new { id = module.Id });
    }


    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var module = await _moduleRepository.GetModuleByIdAsync(id);

        if (module == null)
        {
            _logger.LogError("[ModuleController] Module not found with moduleId {ModuleId}", id);
            return NotFound();
        }

        if (!await _moduleRepository.DeleteAsync(module.Id))
        {
            _logger.LogError("[ModuleController] Deletion failed for module with moduleId {ModuleId}", id);
            return BadRequest("Module deletion failed");
        }

        _logger.LogInformation("[ModuleController] Deleted module with moduleId {ModuleId}", id);
        return RedirectToAction("Index", "Home");
    }
}
