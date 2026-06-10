namespace Import.ImportData;

using System;

using Base.Tools.CsvImport;

internal class MatchCsv
{
    public int pbp_id { get; set; }

    [CsvImportFormat(Format = "dd MMM yy", Culture = "en-us")]
    public DateOnly date { get; set; }

    public required string tny_name   { get; set; }
    public required string tour       { get; set; }
    public required string draw       { get; set; }
    public required string server1    { get; set; }
    public required string server2    { get; set; }
    public          int    winner     { get; set; }
    public required string pbp        { get; set; }
    public required string score      { get; set; }
    public          int    adf_flag   { get; set; }
    public          int    wh_minutes { get; set; }
}