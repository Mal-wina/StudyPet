using System.ComponentModel.DataAnnotations;
using BasicStudyPet.Enums;

namespace BasicStudyPet.DTOs;

public class PetDto
{

    public int Id { get; set; }

    [Required(ErrorMessage = "Your pet needs a name.")]
    [StringLength(20, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [EnumDataType(typeof(PetType))]
    public PetType PetType { get; set; }

    public int WeightGrams { get; set; }


}