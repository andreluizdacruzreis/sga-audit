using SGA.Domain.Common;
namespace SGA.Domain.Entities;
public sealed class TicketSlaPolicy : AuditableEntity
{
 private TicketSlaPolicy(){}
 public TicketSlaPolicy(string actor){CreatedBy=actor;}
 public string Name{get;set;}="";
 public string ScopeKey{get;set;}="global";
 public Guid? DepartmentId{get;set;}
 public Guid? CategoryId{get;set;}
 public string Priority{get;set;}="Normal";
 public int ResponseMinutes{get;set;}=480;
 public int ResolutionMinutes{get;set;}=4320;
 public Guid? CalendarId{get;set;}
 public bool AllowPause{get;set;}
 public bool AlertsEnabled{get;set;}
 public int WarningMinutes{get;set;}=60;
 public int EscalationMinutes{get;set;}=30;
 public bool Active{get;set;}=true;
 public Guid Revision{get;set;}=Guid.NewGuid();
 public void Change(string actor){Revision=Guid.NewGuid();Touch(actor);}
 public static string Calculate(string impact,string urgency)=> (impact,urgency) switch
 {
 ("Low","Low")=>"Low",("Low","Medium")=>"Normal",("Low","High")=>"High",
 ("Medium","Low")=>"Normal",("Medium","Medium")=>"Normal",("Medium","High")=>"High",
 ("High","Low")=>"High",("High","Medium")=>"High",("High","High")=>"Critical",
 _=>throw new ArgumentException("Selecione impacto e urgência válidos.")
 };
}
