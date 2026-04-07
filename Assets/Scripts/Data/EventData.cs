using System;

// ============================================================
// EventData — Represents a scheduled event in a room
// Part of: CampusAR Navigator
// ============================================================
[Serializable]
public class EventData
{
    public string eventName;
    public string startTime;  // Format "HH:mm"
    public string endTime;    // Format "HH:mm"
    public string organizer;
    public string eventType;  // "Lecture", "Workshop", "Club", "Exam", "Other"

    /// <summary>
    /// Checks if this event is currently happening based on system time.
    /// </summary>
    /// <returns>True if current time is between start and end time.</returns>
    public bool IsHappeningNow()
    {
        if (string.IsNullOrEmpty(startTime) || string.IsNullOrEmpty(endTime))
            return false;

        if (TimeSpan.TryParse(startTime, out TimeSpan start) && TimeSpan.TryParse(endTime, out TimeSpan end))
        {
            TimeSpan now = DateTime.Now.TimeOfDay;
            return now >= start && now <= end;
        }

        return false;
    }
}
