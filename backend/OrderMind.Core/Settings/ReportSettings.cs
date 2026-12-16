namespace OrderMind.Core.Settings;

/// <summary>Bound from the "Reports" section of appsettings.json.</summary>
public class ReportSettings
{
    public const string SectionName = "Reports";

    /// <summary>Hours to add to UTC to get the shop's local time (Pakistan = 5). Decides what "today" means.</summary>
    public int UtcOffsetHours { get; set; } = 5;
}
