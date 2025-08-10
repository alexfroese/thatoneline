using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThatOneLine.Core.Entities;

namespace ThatOneLine.Infrastructure.Data.Configurations;

public class SubtitleTrackConfiguration : IEntityTypeConfiguration<SubtitleTrack>
{
    public void Configure(EntityTypeBuilder<SubtitleTrack> builder)
    {
        builder.ToTable("subtitle_tracks");

        builder.HasOne<Episode>()
            .WithMany()
            .HasForeignKey(s => s.EpisodeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.Format)
            .HasConversion<string>();
    }
}
