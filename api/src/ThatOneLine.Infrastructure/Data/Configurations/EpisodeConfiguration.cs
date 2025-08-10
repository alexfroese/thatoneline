using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ThatOneLine.Core.Entities;

namespace ThatOneLine.Infrastructure.Data.Configurations;

public class EpisodeConfiguration : IEntityTypeConfiguration<Episode>
{
    public void Configure(EntityTypeBuilder<Episode> builder)
    {
        builder.ToTable("episodes");

        builder
            .HasOne<Series>()
            .WithMany()
            .HasForeignKey(e => e.SeriesId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
