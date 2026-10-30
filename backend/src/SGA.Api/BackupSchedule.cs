using SGA.Domain.Entities;
namespace SGA.Api;
public static class BackupSchedule
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo");
    public static DateOnly LocalDate(DateTimeOffset value) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(value, Zone).DateTime);
    public static DateTimeOffset At(DateOnly date, int minutes)
    {
        var local = date.ToDateTime(new TimeOnly(minutes / 60, minutes % 60), DateTimeKind.Unspecified);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, Zone), TimeSpan.Zero);
    }
    public static bool Matches(BackupRoutine r, DateOnly date) => date >= r.StartOn && (r.Frequency switch {
        "Daily" => true,
        "Weekly" => (int)date.DayOfWeek == r.Weekday,
        "Monthly" => date.Day == Math.Min(r.DayOfMonth, DateTime.DaysInMonth(date.Year, date.Month)),
        "Yearly" => date.Month == r.MonthOfYear && date.Day == Math.Min(r.DayOfMonth, DateTime.DaysInMonth(date.Year, date.Month)),
        _ => false
    });
    public static bool IsSlot(BackupRoutine r, DateTimeOffset slot) => Matches(r, LocalDate(slot)) && At(LocalDate(slot), r.RunAtMinutes) == slot;
    public static DateTimeOffset? LastDue(BackupRoutine r, DateTimeOffset now)
    {
        var date = LocalDate(now);
        for(var i=0;i<=370;i++) { var d=date.AddDays(-i); if(d<r.StartOn)break; var slot=At(d,r.RunAtMinutes);if(Matches(r,d)&&slot<=now)return slot; }
        return null;
    }
    public static DateTimeOffset? NextDue(BackupRoutine r, DateTimeOffset now)
    {
        var date = LocalDate(now); if(date<r.StartOn)date=r.StartOn;
        for(var i=0;i<=370;i++) {var d=date.AddDays(i);var slot=At(d,r.RunAtMinutes);if(Matches(r,d)&&slot>now)return slot;}
        return null;
    }
}
