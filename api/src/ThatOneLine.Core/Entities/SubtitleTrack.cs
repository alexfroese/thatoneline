using ThatOneLine.Core.Constants;

namespace ThatOneLine.Core.Entities;

public class SubtitleTrack : BaseEntity
{
    public string Language { get; private set; }
    public FileFormat Format { get; private set; }
    public Guid EpisodeId { get; private set; }

    public SubtitleTrack(Episode episode, string language, FileFormat format)
    {
        ArgumentNullException.ThrowIfNull(episode, nameof(episode));
        ArgumentException.ThrowIfNullOrWhiteSpace(language, nameof(language));

        Language = language;
        Format = format;
    }

    public SubtitleTrack(Guid episodeId, string language, FileFormat format)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(language, nameof(language));

        EpisodeId = episodeId;
        Language = language;
        Format = format;
    }

    private SubtitleTrack()
    {
        Language = null!;
    }
}
