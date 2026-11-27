using System.ComponentModel.DataAnnotations;

namespace StudyPet.DTOs;


public class SubmitAnswersDto
{
    [Range(1, int.MaxValue, ErrorMessage = "ModuleId is required.")]
    public int ModuleId { get; set; }

    [MinLength(1, ErrorMessage = "Select an answer first.")]
    public List<AnswerDto> Answers { get; set; } = [];



}