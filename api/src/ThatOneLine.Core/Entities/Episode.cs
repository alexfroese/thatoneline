namespace ThatOneLine.Core.Entities;

public class Episode : BaseEntity
{
    public int Season { get; private set; }
    public int Number { get; private set; }
    public string Title { get; private set; }
    public Guid SeriesId { get; private set; }

    public Episode(Series series, int season, int number, string title)
    {
        ArgumentNullException.ThrowIfNull(series, nameof(series));
        ArgumentOutOfRangeException.ThrowIfNegative(season, nameof(season));
        ArgumentOutOfRangeException.ThrowIfNegative(number, nameof(number));
        ArgumentException.ThrowIfNullOrWhiteSpace(title, nameof(title));

        SeriesId = series.Id;
        Season = season;
        Number = number;
        Title = title;
    }

    public Episode(Guid seriesId, int season, int number, string title)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(season, nameof(season));
        ArgumentOutOfRangeException.ThrowIfNegative(number, nameof(number));
        ArgumentException.ThrowIfNullOrWhiteSpace(title, nameof(title));

        SeriesId = seriesId;
        Season = season;
        Number = number;
        Title = title;
    }

    private Episode()
    {
        Title = null!;
    }
}
