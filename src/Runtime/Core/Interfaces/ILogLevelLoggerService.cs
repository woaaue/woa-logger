using Microsoft.Extensions.Logging;

namespace Woa.Logger
{
    public interface ILogLevelLoggerService
    {
        bool IsEnabled(LogLevel logLevel);
    }
}
