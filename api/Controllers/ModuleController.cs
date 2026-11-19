using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BasicStudyPet.DAL.Repositories;
using SQLitePCL;
using BasicStudyPet.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BasicStudyPet.DAL.Repositories;

namespace BasicStudyPet.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ModuleController : ControllerBase
{
    private readonly IModuleRepository _moduleRepository;
    private readonly ILogger<ModuleController> _logger;

    public ModuleController(IModuleRepository moduleRepository, ILogger<ModuleController> logger)
    {
        _moduleRepository = moduleRepository;
        _logger = logger;
    }


    [HttpGet]
    public async Task<IActionResult> GetAllModules()
    {
        var modules = await _moduleRepository.GetAllAsync();

        if (modules == null)
        {
            _logger.LogWarning("[ModuleController] Failed to get modules");
            return StatusCode(500, "Internal server error");
        }

        var moduleDtos = modules.Select(m => new ModuleDto
        {
            Id = m.Id,
            Name = m.Name,
            Description = m.Description,
        });


        return Ok(moduleDtos);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetModule(int id)
    {
        var module = await _moduleRepository.GetModuleWithTasksByIdAsync(id);

        if (module == null)
        {
            _logger.LogError("[ModuleController] Module not found with moduleId {ModuleId}", id);
            return NotFound("Module not found for the moduleId");
        }


        var moduleDetailDto = new ModuleDetailDto
        {
            Id = module.Id,
            Name = module.Name,
            Description = module.Description,
            Tasks = module.AllTasks
            .OrderBy(t => t.SortOrder)
            .Select(t => new ModuleTaskDto
            {
                Id = t.Id,
                Question = t.Question,
                SortOrder = t.SortOrder,
                Options = t.Options.Select(o => new TaskOptionDto
                {
                    Id = o.Id,
                    Text = o.Text

                }).ToList()
            }).ToList()
        };

        return Ok(moduleDetailDto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] ModuleDto moduleDto)
    {
        if (moduleDto == null)
        {
            return BadRequest("Module can not be null");

        }

        var moduleCount = await _moduleRepository.CountAsync();
        if (moduleCount == null)
        {
            _logger.LogWarning("[ModuleController] Failed to get moduleCount");
            return StatusCode(500, "Internal server error");
        }
        if (moduleCount >= 12)
        {
            _logger.LogWarning("[ModuleController] Maximum number of modules has been reached");
            return BadRequest("Can not exceed maximum of 12 modules");
        }

        Module module = new Module
        {
            Name = moduleDto.Name,
            Description = moduleDto.Description

        };

        if (!await _moduleRepository.CreateAsync(module))
        {
            _logger.LogError("[ModuleController] Failed to create module for {ModuleName}", module.Name);
            return StatusCode(500, "Internal server error, failed to create module");
        }

        _logger.LogInformation("[ModuleController] Module created with moduleId {ModuleId}", module.Id);

        ModuleDto returnDto = MapEntityToDto(module);

        return CreatedAtAction(nameof(GetModule), new { id = module.Id }, returnDto);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] ModuleDto moduleDto)
    {
        if (moduleDto == null)
        {
            _logger.LogError("[ModuleController] Module data was null at update");
            return BadRequest("Module data can not be null");
        }

        var existing = await _moduleRepository.GetModuleByIdAsync(id);

        if (existing == null)
        {
            _logger.LogError("[ModuleController] Module not found with moduleId {ModuleId}", id);
            return NotFound("Module not found");
        }


        existing.Name = moduleDto.Name;
        existing.Description = moduleDto.Description;

        if (!await _moduleRepository.UpdateAsync(existing))
        {
            _logger.LogError("[ModuleController] Failed to update module with {ModuleName}", moduleDto.Name);
            return StatusCode(500, "Internal server error");
        }

        ModuleDto returnDto = MapEntityToDto(existing);

        _logger.LogInformation("[ModuleController] Module updated with moduleId {ModuleId}", existing.Id);
        return Ok(returnDto);
    }


    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var module = await _moduleRepository.GetModuleByIdAsync(id);

        if (module == null)
        {
            _logger.LogError("[ModuleController] Module not found with moduleId {ModuleId}", id);
            return NotFound("Module not found");
        }

        if (!await _moduleRepository.DeleteAsync(module.Id))
        {
            _logger.LogError("[ModuleController] Deletion failed for module with moduleId {ModuleId}", id);
            return BadRequest("Module deletion failed");
        }

        _logger.LogInformation("[ModuleController] Deleted module with moduleId {ModuleId}", id);
        return NoContent();
    }




    private static ModuleDto MapEntityToDto(Module module)
    {
        return new ModuleDto
        {
            Id = module.Id,
            Name = module.Name,
            Description = module.Description
        };
    }
}
