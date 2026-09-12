using System.ComponentModel.DataAnnotations;

namespace OCLive.Infrastructure.Configuration;

public sealed class MySqlOptions
{
    public const string SectionName = "MySQL";

    [Required]
    public string Server { get; set; } = string.Empty;

    [Range(1, 65535)]
    public uint Port { get; set; } = 3306;

    [Required]
    public string Database { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
