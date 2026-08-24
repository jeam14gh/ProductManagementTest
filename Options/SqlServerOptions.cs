using System.ComponentModel.DataAnnotations;

namespace ProductManagementTest.Options;

public sealed class SqlServerOptions
{
    public const string SectionName = "SqlServer";

    [Required]
    public string ConnectionString { get; init; } = string.Empty;
}
