using Microsoft.Extensions.Logging;
using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public void Handle(Exception exception, string operation)
    {
        ArgumentNullException.ThrowIfNull(exception);
        logger.LogError(exception, "Unhandled application exception during {Operation}", operation);
    }
}
