using BasicStudyPet.Models;

namespace BasicStudyPet.Services;

public class StreakService
{
    public void UpdateStreak(User user)
    {
        // changing the UTC timezone to norwegian timezone 
        var norwayZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Oslo");

        DateTimeOffset utcNow = DateTimeOffset.UtcNow;
        DateTimeOffset norwayTime = TimeZoneInfo.ConvertTime(utcNow, norwayZone);

        DateOnly norwayToday = DateOnly.FromDateTime(norwayTime.DateTime);

        if (user.LastActiveDate == norwayToday)
        {
            return;
        }

        if (user.LastActiveDate == norwayToday.AddDays(-1))
        {
            user.Streak++;
        }
        else
        {
            user.Streak = 1;
        }

        user.LastActiveDate = norwayToday;

        if (user.Streak > user.LongestStreak)
        {
            user.LongestStreak = user.Streak;
        }
    }
}