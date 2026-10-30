namespace SGA.Api;
public static class BackupHealth
{
    public static string Occurrence(bool active,DateTimeOffset? due,string? outcome,int graceMinutes,DateTimeOffset now)
        => !active?"Inactive":due==null?"Scheduled":outcome??(due.Value.AddMinutes(graceMinutes)<=now?"Overdue":"Waiting");
    public static string RecoveryPoint(bool active,DateTimeOffset? point,int rpoMinutes,string occurrence,DateTimeOffset now)
        => !active?"Inactive":point!=null?((now-point.Value).TotalMinutes>rpoMinutes?"Outside":"Within")
            :occurrence is "Scheduled" or "Waiting"?"Waiting":"Missing";
}
