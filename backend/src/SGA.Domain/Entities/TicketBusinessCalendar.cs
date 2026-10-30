using SGA.Domain.Common;
using System.Text.Json;
namespace SGA.Domain.Entities;
public sealed class TicketBusinessCalendar:AuditableEntity
{
 private TicketBusinessCalendar(){}
 public TicketBusinessCalendar(string actor){CreatedBy=actor;}
 public string Name{get;set;}="";
 public int WeekDaysMask{get;set;}=31;
 public int StartMinute{get;set;}=480;
 public int EndMinute{get;set;}=1080;
 public string HolidaysJson{get;set;}="[]";
 public bool Active{get;set;}=true;
 public Guid Revision{get;set;}=Guid.NewGuid();
 public void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
 public TicketCalendarSnapshot Snapshot()=>new(Name,WeekDaysMask,StartMinute,EndMinute,JsonSerializer.Deserialize<string[]>(HolidaysJson)??[]);
}
public sealed record TicketCalendarSnapshot(string Name,int WeekDaysMask,int StartMinute,int EndMinute,string[] Holidays);
public static class TicketWorkingClock
{
 public const string Zone="America/Sao_Paulo";
 private static readonly TimeZoneInfo TimeZone=TimeZoneInfo.FindSystemTimeZoneById(Zone);
 public static TicketCalendarSnapshot? Read(string json)=>string.IsNullOrEmpty(json)?null:JsonSerializer.Deserialize<TicketCalendarSnapshot>(json);
 public static void Validate(TicketCalendarSnapshot c){if(c.WeekDaysMask is <1 or >127||c.StartMinute is <0 or >1439||c.EndMinute<=c.StartMinute||c.EndMinute>1440||c.Holidays.Length>1000||c.Holidays.Any(x=>!DateOnly.TryParseExact(x,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out _)))throw new ArgumentException("Informe dias de atendimento, intervalo diário válido e até 1000 feriados no formato AAAA-MM-DD.");}
 private static (DateTimeOffset Start,DateTimeOffset End)? Window(DateOnly day,TicketCalendarSnapshot c,HashSet<string> holidays){
 var bit=((int)day.DayOfWeek+6)%7;if((c.WeekDaysMask&(1<<bit))==0||holidays.Contains(day.ToString("yyyy-MM-dd")))return null;
 var local=day.ToDateTime(TimeOnly.MinValue,DateTimeKind.Unspecified);var a=local.AddMinutes(c.StartMinute);var b=local.AddMinutes(c.EndMinute);
 if(TimeZone.IsInvalidTime(a)||TimeZone.IsInvalidTime(b))throw new ArgumentException("O expediente cruza uma hora local inválida na zona de Brasília. Revise o calendário.");
 return(new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(a,TimeZone)),new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(b,TimeZone)));
 }
 public static DateTimeOffset Add(DateTimeOffset start,TimeSpan duration,TicketCalendarSnapshot? c){
 if(duration<TimeSpan.Zero)throw new ArgumentException("Duração negativa.");if(c==null)return start.Add(duration);Validate(c);if(duration==TimeSpan.Zero)return start;
 var remaining=duration.Ticks;var holidays=c.Holidays.ToHashSet();var day=DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(start,TimeZone).DateTime);
 for(int i=0;i<3660;i++,day=day.AddDays(1)){var w=Window(day,c,holidays);if(!w.HasValue)continue;var cursor=start>w.Value.Start?start:w.Value.Start;var available=(w.Value.End-cursor).Ticks;if(available<=0)continue;if(remaining<=available)return cursor.AddTicks(remaining);remaining-=available;}
 throw new ArgumentException("A meta ultrapassa dez anos nesse expediente. Reduza o prazo ou amplie o calendário.");
 }
 public static bool IsOpen(DateTimeOffset now,TicketCalendarSnapshot? c){if(c==null)return true;Validate(c);var day=DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now,TimeZone).DateTime);var w=Window(day,c,c.Holidays.ToHashSet());return w.HasValue&&now>=w.Value.Start&&now<w.Value.End;}
 public static TimeSpan Elapsed(DateTimeOffset start,DateTimeOffset end,TicketCalendarSnapshot? c){
 if(end<start)throw new ArgumentException("Fim anterior ao início da pausa.");if(c==null)return end-start;Validate(c);var day=DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(start,TimeZone).DateTime);var last=DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(end,TimeZone).DateTime);if(last.DayNumber-day.DayNumber>=3660)throw new ArgumentException("Pausa superior ao horizonte suportado de dez anos.");
 long ticks=0;var holidays=c.Holidays.ToHashSet();for(;day<=last;day=day.AddDays(1)){var w=Window(day,c,holidays);if(!w.HasValue)continue;var a=start>w.Value.Start?start:w.Value.Start;var b=end<w.Value.End?end:w.Value.End;if(b>a)ticks+=(b-a).Ticks;}return TimeSpan.FromTicks(ticks);
 }
}
