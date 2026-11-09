using Microsoft.AspNetCore.Identity;
namespace BasicStudyPet.Models

{
    public class User : IdentityUser
    {

        public string Nickname { get; set; } = "";
        public int Wallet { get; set; }
        public int Streak { get; set; }
        public int LongestStreak { get; set; }
        public DateOnly? LastActiveDate { get; set; }



        public Pet Pet { get; set; } = null!;
        public List<TaskAttemptLog> TaskAttempts { get; set; } = [];
        public List<UserQuest> Quests { get; set; } = [];
        public List<UserAchievement> Achievements { get; set; } = [];

        public string ProfilePicture { get; set; } = "";

    }
}




