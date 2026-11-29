using StudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using StudyPet.DTOs;
using StudyPet.DAL.Repositories;
using Microsoft.AspNetCore.Identity;
using StudyPet.Services;

namespace StudyPet.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ModuleTaskController : ControllerBase
{
    private readonly ILogger<ModuleTaskController> _logger;
    private readonly IModuleTaskRepository _moduleTaskRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly UserManager<User> _userManager;
    private readonly QuizService _quizService;


    public ModuleTaskController(
        IModuleRepository moduleRepository,
        IModuleTaskRepository moduleTaskRepository,
        ILogger<ModuleTaskController> logger,
        UserManager<User> userManager,
        QuizService quizService)
    {
        _moduleTaskRepository = moduleTaskRepository;
        _moduleRepository = moduleRepository;
        _logger = logger;
        _userManager = userManager;
        _quizService = quizService;
    }


    [HttpPost("submit")]
    public async Task<IActionResult> SubmitAnswer([FromBody] SubmitAnswersDto dto)
    {
        var userId = _userManager.GetUserId(User)!;
        var result = await _quizService.SubmitAnswersAsync(userId, dto);
        return Ok(result);

    }


    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] ModuleTaskAdminDto dto)
    {

        if (await _moduleRepository.GetModuleByIdAsync(dto.ModuleId) == null)
        {
            _logger.LogError("[ModuleTaskController] Module not found for moduleId {ModuleId}", dto.ModuleId);
            return BadRequest("Module does not exist");
        }

        var duplicate = await _moduleTaskRepository.SortOrderExistsAsync(
            dto.ModuleId, dto.SortOrder);

        if (duplicate)
        {
            return BadRequest("This question number already exists in this module.");
        }

        var task = new ModuleTask
        {
            ModuleId = dto.ModuleId,
            DifficultyId = dto.DifficultyId,
            Question = dto.Question,
            SortOrder = dto.SortOrder,
            Explanation = dto.Explanation
        };

        task.Options.Add(new TaskOption
        {
            Text = dto.OptionA,
            IsCorrect = dto.CorrectOption == "A"
        });

        task.Options.Add(new TaskOption
        {
            Text = dto.OptionB,
            IsCorrect = dto.CorrectOption == "B"
        });

        task.Options.Add(new TaskOption
        {
            Text = dto.OptionC,
            IsCorrect = dto.CorrectOption == "C"
        });

        task.Options.Add(new TaskOption
        {
            Text = dto.OptionD,
            IsCorrect = dto.CorrectOption == "D"
        });

        if (!await _moduleTaskRepository.CreateAsync(task))
        {
            _logger.LogError("[ModuleTaskController] Failed to create task for moduleId {ModuleId}", dto.ModuleId);
            return StatusCode(500, "Failed to create task");
        }
        _logger.LogInformation("[ModuleTaskController] Task created with TaskId {TaskId}", task.Id);

        dto.Id = task.Id;
        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTask(int id)
    {
        var task = await _moduleTaskRepository.GetTaskWithOptionsAsync(id);


        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found for TaskId {TaskId}", id);
            return NotFound("Task not found.");
        }

        var options = task.Options.ToList();
        var model = new ModuleTaskAdminDto
        {
            Id = task.Id,
            ModuleId = task.ModuleId,
            DifficultyId = task.DifficultyId,
            Question = task.Question,
            SortOrder = task.SortOrder,
            Explanation = task.Explanation,

            OptionA = options.Count > 0 ? options[0].Text : "",
            OptionB = options.Count > 1 ? options[1].Text : "",
            OptionC = options.Count > 2 ? options[2].Text : "",
            OptionD = options.Count > 3 ? options[3].Text : ""
        };

        if (options.Count > 0 && options[0].IsCorrect)
        {
            model.CorrectOption = "A";
        }
        else if (options.Count > 1 && options[1].IsCorrect)
        {
            model.CorrectOption = "B";
        }
        else if (options.Count > 2 && options[2].IsCorrect)
        {
            model.CorrectOption = "C";
        }
        else if (options.Count > 3 && options[3].IsCorrect)
        {
            model.CorrectOption = "D";
        }

        return Ok(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ModuleTaskAdminDto dto)
    {

        var existing = await _moduleTaskRepository.GetTaskWithOptionsAsync(id);

        if (existing == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found for TaskId {TaskId}", id);
            return NotFound("Task not found");
        }

        var duplicate = await _moduleTaskRepository.SortOrderExistsAsync(
                existing.ModuleId, dto.SortOrder, id);

            if(duplicate)
        {
            return BadRequest("This question number already exists in this module.");
        }


        existing.DifficultyId = dto.DifficultyId;
        existing.Question = dto.Question;
        existing.SortOrder = dto.SortOrder;
        existing.Explanation = dto.Explanation;

        var options = existing.Options.ToList();

        if (options.Count >= 4)
        {
            options[0].Text = dto.OptionA;
            options[0].IsCorrect = dto.CorrectOption == "A";

            options[1].Text = dto.OptionB;
            options[1].IsCorrect = dto.CorrectOption == "B";

            options[2].Text = dto.OptionC;
            options[2].IsCorrect = dto.CorrectOption == "C";

            options[3].Text = dto.OptionD;
            options[3].IsCorrect = dto.CorrectOption == "D";
        }
        else
        {
            _logger.LogWarning("[ModuleTaskController] TaskId {TaskId} has fewer than 4 options, option changes were not saved", existing.Id);
            return StatusCode(500, "Task does not have 4 options, options were not updated.");
        }

        if (!await _moduleTaskRepository.UpdateAsync(existing))
        {
            _logger.LogError("[ModuleTaskController] Failed to update task with TaskId {TaskId}", existing.Id);
            return StatusCode(500, "Failed to update task.");
        }
        _logger.LogInformation("[ModuleTaskController] Task updated with TaskId {TaskId}", existing.Id);

        dto.Id = existing.Id;
        dto.ModuleId = existing.ModuleId;
        return Ok(dto);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _moduleTaskRepository.GetTaskByIdAsync(id);
        if (task == null)
        {
            _logger.LogError("[ModuleTaskController] Task not found for TaskId {TaskId}", id);
            return NotFound("Task not found.");
        }

        if (!await _moduleTaskRepository.DeleteModuleTaskAsync(id))
        {
            _logger.LogError("[ModuleTaskController] Deletion failed for task with TaskId {TaskId}", id);
            return BadRequest("Task deletion failed");
        }
        _logger.LogInformation("[ModuleTaskController] Deleted task with TaskId {TaskId}", id);
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("difficulties")]
    public async Task<IActionResult> GetDifficulties()
    {
        var difficulties = await _moduleRepository.GetAllDifficultiesAsync();
        if (difficulties == null)
        {
            _logger.LogError("[ModuleTaskController] Could not load difficulties");
            return StatusCode(500, "Could not load difficulties.");
        }

        var dtos = difficulties.Select(d => new DifficultyDto
        {
            Id = d.Id,
            DifficultyLevel = d.DifficultyLevel,
            CoinsGranted = d.CoinsGranted
        }).ToList();

        return Ok(dtos);
    }

}
