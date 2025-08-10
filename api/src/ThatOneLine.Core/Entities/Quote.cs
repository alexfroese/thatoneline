namespace ThatOneLine.Core.Entities;

public class Quote : BaseEntity
{
    public long StartMs { get; private set; }
    public long EndMs { get; private set; }
    public string Text { get; private set; }

    public Guid EpisodeId { get; private set; }
    public Guid TrackId { get; private set; }

    public Quote(Episode episode, SubtitleTrack track, long startMs, long endMs, string text)
    {
        ArgumentNullException.ThrowIfNull(episode, nameof(episode));
        ArgumentNullException.ThrowIfNull(track, nameof(track));
        ArgumentOutOfRangeException.ThrowIfNegative(startMs, nameof(startMs));
        ArgumentOutOfRangeException.ThrowIfNegative(endMs, nameof(endMs));
        ArgumentException.ThrowIfNullOrWhiteSpace(text, nameof(text));

        EpisodeId = episode.Id;
        TrackId = track.Id;
        StartMs = startMs;
        EndMs = endMs;
        Text = text;
    }

    public Quote(Guid episodeId, Guid trackId, long startMs, long endMs, string text)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(startMs, nameof(startMs));
        ArgumentOutOfRangeException.ThrowIfNegative(endMs, nameof(endMs));
        ArgumentException.ThrowIfNullOrWhiteSpace(text, nameof(text));

        EpisodeId = episodeId;
        TrackId = trackId;
        StartMs = startMs;
        EndMs = endMs;
        Text = text;
    }

    private Quote()
    {
        Text = null!;
    }
}
