using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThatOneLine.Core.Entities;

namespace ThatOneLine.Infrastructure.Data.Configurations;

public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
{
    public void Configure(EntityTypeBuilder<Quote> builder)
    {
        builder.ToTable("quotes");

        builder
            .HasOne<Episode>()
            .WithMany()
            .HasForeignKey(q => q.EpisodeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne<SubtitleTrack>()
            .WithMany()
            .HasForeignKey(q => q.TrackId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
