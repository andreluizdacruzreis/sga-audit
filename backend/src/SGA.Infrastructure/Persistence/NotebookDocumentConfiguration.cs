using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SGA.Domain.Entities;
namespace SGA.Infrastructure.Persistence;
internal sealed class NotebookDocumentConfiguration : IEntityTypeConfiguration<NotebookDocument>
{
    public void Configure(EntityTypeBuilder<NotebookDocument> b)
    {
        b.ToTable("notebook_documents", t => {
            t.HasCheckConstraint("CK_notebook_document_kind", "\"Kind\" IN ('Delivery', 'Return', 'SignedDelivery', 'SignedReturn')");
            t.HasCheckConstraint("CK_notebook_document_size", "\"Size\" > 0 AND \"Size\" <= 10485760 AND octet_length(\"Content\") = \"Size\"");
            t.HasCheckConstraint("CK_notebook_document_term", "(\"Kind\" IN ('Delivery','Return') AND \"TermId\" IS NULL) OR (\"Kind\" IN ('SignedDelivery','SignedReturn') AND \"TermId\" IS NOT NULL)");
        });
        b.HasKey(x => x.Id);
        b.Property(x => x.Kind).HasMaxLength(30).IsRequired();
        b.Property(x => x.FileName).HasMaxLength(180).IsRequired();
        b.Property(x => x.Content).HasColumnType("bytea").IsRequired();
        b.Property(x => x.Sha256).HasMaxLength(64).IsRequired();
        b.Property(x => x.SnapshotJson).HasColumnType("text").IsRequired();
        b.Property(x => x.Reason).HasMaxLength(1000).IsRequired();
        b.HasOne<NotebookCustody>().WithMany().HasForeignKey(x => x.CustodyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<NotebookDocument>().WithMany().HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.CustodyId, x.Kind }).IsUnique().HasFilter("\"TermId\" IS NULL");
        b.HasIndex(x => new { x.CustodyId, x.Sha256 }).IsUnique();
        b.HasIndex(x => x.TermId);
    }
}
