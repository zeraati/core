using System.Runtime.CompilerServices;

namespace Microsoft.Extensions.Logging;

public static class LoggerExtension
{
    public static void LogException(this ILogger logger, Exception exception, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
    {
        logger.LogCritical(exception, "[CUSTOM-LOG:Error] {File}:{Line}", Path.GetFileName(file), line);
    }

    public static void LogInfo(this ILogger logger, object value, [CallerArgumentExpression(nameof(value))] string name = "", [CallerFilePath] string file = "", [CallerLineNumber] int line = 0)
    {
        logger.LogCritical("[CUSTOM-LOG:Information] {File}:{Line} | {Name}: {Data}", Path.GetFileName(file), line, name, Common.Json.Serialize(value));
    }
}
