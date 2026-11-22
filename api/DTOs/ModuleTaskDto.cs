using StudyPet.Enums;

namespace StudyPet.DTOs;

public class ModuleTaskDto
{
    public int Id { get; set; }
    public string Question { get; set; } = "";
    public int SortOrder { get; set; } = 0;
    public List<TaskOptionDto> Options { get; set; } = [];




}