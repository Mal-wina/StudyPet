using BasicStudyPet.Enums;

namespace BasicStudyPet.DTOs;

public class ModuleTaskDto
{
    public int Id { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public string Question { get; set; } = "";
    public int SortOrder { get; set; } = 0;
    public string Explanation { get; set; } = "";
    public List<TaskOptionDto> Options { get; set; } = [];




}