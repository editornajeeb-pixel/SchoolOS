using Microsoft.Extensions.Logging;
using SchoolOS.Shared.Constants;
using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public sealed class RollingFileLoggerProvider(IStorageService storage) : ILoggerProvider
{
    public ILogger CreateLogger(string categoryName) => new RollingFileLogger(storage, categoryName);
    public void Dispose() { }

    private sealed class RollingFileLogger(IStorageService storage, string categoryName) : ILogger
    {
        private static readonly object WriteLock = new();

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Information;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel)) return;
            var exceptionDetail = exception is null ? string.Empty : $"|{exception}";
            var message = $"{DateTimeOffset.UtcNow:O}|{logLevel}|{categoryName}|{eventId.Id}|{formatter(state, exception)}{exceptionDetail}{Environment.NewLine}";
            lock (WriteLock)
            {
                storage.AppendText(StorageAreas.Logs, $"application-{DateTime.UtcNow:yyyyMMdd}.log", message);
            }
        }
    }
}
