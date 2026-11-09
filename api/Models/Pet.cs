using BasicStudyPet.Enums;

namespace BasicStudyPet.Models
{
    public class Pet
    {
        public int Id { get; set; }

        public string UserId { get; set; } = "";

        public User User { get; set; } = null!;

        //Validation is in CreatePetViewModel.cs
        public string Name { get; set; } = "";

        //Grams
        public int WeightGrams { get; set; }

        public PetType PetType { get; set; }


        public List<FeedingLog> FeedingLog { get; set; } = [];


    }
}