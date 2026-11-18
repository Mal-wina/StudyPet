using System.ComponentModel.DataAnnotations;


namespace BasicStudyPet.DTOs;

public class ModuleDto
{

    public int Id { get; set; }

    [Required(ErrorMessage = "The module name is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "The name must be between 3 and 100 characters")]
    public string Name { get; set; } = "";

    [StringLength(1000)]
    public string? Description { get; set; }

}
