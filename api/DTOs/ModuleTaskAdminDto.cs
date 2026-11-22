using System.ComponentModel.DataAnnotations;

namespace StudyPet.DTOs;

public class ModuleTaskAdminDto
{
    public int Id { get; set; }
    public int ModuleId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a difficulty")]
    public int DifficultyId { get; set; }

    [Required(ErrorMessage = "The question is required")]
    [StringLength(500)]
    public string Question { get; set; } = "";

    [Range(1, 100, ErrorMessage = "Question number must be between 1 and 100")]
    public int SortOrder { get; set; }

    [StringLength(1000)]
    public string? Explanation { get; set; }

    [Required(ErrorMessage = "Option A is required")]
    [StringLength(200)]
    public string OptionA { get; set; } = "";
    [Required(ErrorMessage = "Option B is required")]
    [StringLength(200)]
    public string OptionB { get; set; } = "";
    [Required(ErrorMessage = "Option C is required")]
    [StringLength(200)]
    public string OptionC { get; set; } = "";
    [Required(ErrorMessage = "Option D is required")]
    [StringLength(200)]
    public string OptionD { get; set; } = "";

    [Required(ErrorMessage = "Choose the correct answer")]
    [RegularExpression("^[ABCD]$", ErrorMessage = "The correct answer must be A, B, C or D")]
    public string CorrectOption { get; set; } = "";
}