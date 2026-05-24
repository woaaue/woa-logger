namespace Woa.Logger
{
    public interface ILoggerService : ILogLevelLoggerService,
        IMessageLoggerService,
        IExceptionLoggerService,
        IInterpolatedStringLoggerService
    {
    }
}
