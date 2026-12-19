namespace Studify.Common.Settings;

public class NotificationSettings
{
    public const string SectionName = "Notifications";

    // How often the background worker checks for alerts to send.
    public int IntervalMinutes { get; set; } = 60;

    // Send deadline reminders this many days before the deadline.
    public int[] DeadlineReminderDays { get; set; } = [7, 3, 1];

    // Turn the background worker on/off.
    public bool Enabled { get; set; } = true;
}
