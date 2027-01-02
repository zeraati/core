using Common.Entity;
using Common.Extension;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace Common;

public class ApplicationLog:BaseEntity
{
    public ApplicationLog(LogLevel level, string category, string message, Exception? exception)
    {
        Level = level.ToString();
        Category = category;
        Message = message;
        Exception = exception?.ToString();
        ModifiedAt = DateTime.IranNow;
    }
    private ApplicationLog() { }

    [MaxLength(500)]
    public string Level { get; set; } = null!;

    [MaxLength(1000)]
    public string Category { get; set; } = null!;

    [MaxLength(2000)]
    public string Message { get; set; } = null!;

    [MaxLength(4000)]
    public string? Exception { get; set; }
}
