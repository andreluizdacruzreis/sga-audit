using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;

public sealed class TicketResolutionCycleConfiguration : IEntityTypeConfiguration<TicketResolutionCycle>
{
    public void Configure(EntityTypeBuilder<TicketResolutionCycle> b)
    {
        b.ToTable("ticket_resolution_cycles");
        b.HasKey(x => x.Id);
        b.HasIndex(x => new { x.TicketId, x.ResolvedAt });
        b.HasOne<ServiceTicket>().WithMany().HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.RequesterUserId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.AssignedUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
public sealed class TicketSatisfactionRatingConfiguration : IEntityTypeConfiguration<TicketSatisfactionRating>
{
    public void Configure(EntityTypeBuilder<TicketSatisfactionRating> b)
    {
        b.ToTable("ticket_satisfaction_ratings", t => t.HasCheckConstraint("CK_ticket_rating_score", "\"Score\" BETWEEN 1 AND 5"));
        b.HasKey(x => x.Id);
        b.HasIndex(x => x.CycleId).IsUnique();
        b.Property(x => x.Comment).HasMaxLength(2000).IsRequired();
        b.HasOne<TicketResolutionCycle>().WithMany().HasForeignKey(x => x.CycleId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
