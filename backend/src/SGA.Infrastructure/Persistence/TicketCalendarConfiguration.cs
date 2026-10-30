using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
public sealed class TicketCalendarConfiguration:IEntityTypeConfiguration<TicketBusinessCalendar>
{
 public void Configure(EntityTypeBuilder<TicketBusinessCalendar>b){b.ToTable("ticket_business_calendars",t=>t.HasCheckConstraint("CK_ticket_calendar_window","\"WeekDaysMask\" BETWEEN 1 AND 127 AND \"StartMinute\" BETWEEN 0 AND 1439 AND \"EndMinute\" > \"StartMinute\" AND \"EndMinute\" <= 1440"));b.HasKey(x=>x.Id);b.Property(x=>x.Name).HasMaxLength(120).IsRequired();b.Property(x=>x.HolidaysJson).HasMaxLength(16000).IsRequired();b.Property(x=>x.Revision).IsConcurrencyToken();}
}
