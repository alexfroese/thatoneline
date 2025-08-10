namespace ThatOneLine.Core.Entities;

public class Series : BaseEntity
{
    public string Title { get; private set; }

    public Series(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title, nameof(title));

        Title = title;
    }

    private Series()
    {
        Title = null!;
    }

    public void UpdateTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title, nameof(title));

        Title = title;
    }
}
