namespace Import.ImportData;

public class StatementCsv
{
    public required string Category { get; set; } = null!;

    public required string Politician { get; set; }

    public required string Statement { get; set; }
}