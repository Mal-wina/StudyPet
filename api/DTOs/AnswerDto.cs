using System.ComponentModel.DataAnnotations;

namespace StudyPet.DTOs;

public class AnswerDto
{
    [Range(1, int.MaxValue, ErrorMessage = "TaskId is required.")]
    public int TaskId { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "TaskId is required.")]
    public int OptionId { get; set; }

}