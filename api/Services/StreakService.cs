using StudyPet.Models;

namespace StudyPet.Services;

public class StreakService
{
    public static DateOnly GetNorwayToday()
    {
        var norwayZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Oslo");
        DateTimeOffset norwayTime = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, norwayZone);
        return DateOnly.FromDateTime(norwayTime.DateTime);
    }

    public int GetCurrentStreak(User user)
    {
        var today = GetNorwayToday();
        return user.LastActiveDate >= today.AddDays(-1) ? user.Streak : 0;
    }
    public void UpdateStreak(User user)
    {
        // changing the UTC timezone to norwegian timezone 

        var norwayToday = GetNorwayToday();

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