using System.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Common;

public class ApplicationLoggerProvider<TContext>(IServiceScopeFactory scopeFactory) : ILoggerProvider where TContext : DbContext
{
    [ThreadStatic]
    private static bool isWriting;

    public ILogger CreateLogger(string categoryName) => new ApplicationLogger(scopeFactory, categoryName);

    public void Dispose() { }

    private class ApplicationLogger(IServiceScopeFactory scopeFactory, string categoryName) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        //public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;
        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (IsEnabled(logLevel) == false || isWriting) return;

            isWriting = true;
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<TContext>();
                db.Set<ApplicationLog>().Add(new ApplicationLog(logLevel, categoryName, formatter(state, exception), exception));
                db.SaveChanges();
            }
            catch (Exception logException) { Trace.WriteLine(logException); }
            finally { isWriting = false; }
        }
    }
}
