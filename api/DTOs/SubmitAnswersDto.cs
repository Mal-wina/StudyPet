using System.ComponentModel.DataAnnotations;

namespace StudyPet.DTOs;


public class SubmitAnswersDto
{
    public int ModuleId { get; set; }

    [MinLength(1, ErrorMessage = "Select an answer first.")]
    public List<AnswerDto> Answers { get; set; } = [];



}