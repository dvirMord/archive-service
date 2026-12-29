namespace ArchiveService.Configuration;

public class ArchiveOptions
{
    public const string SectionName = "Archive";

    public int MaxRangeMinutes { get; set; }

    public bool IsComplete() => MaxRangeMinutes > 0;
}
