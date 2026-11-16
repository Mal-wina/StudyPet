using System.ComponentModel.DataAnnotations;
using StudyPet.Enums;


namespace StudyPet.DTOs;

public class PetDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [RegularExpression(
         @"[a-zA-ZæøåÆØÅ ]{3,20}",
         ErrorMessage = "Name must be letters between 3 and 20 characters long.")]
         public string Name { get; set; } = string.Empty;

         [Required]
         public PetType PetType { get; set; }
         
         public int WeightGrams { get; set; }

}