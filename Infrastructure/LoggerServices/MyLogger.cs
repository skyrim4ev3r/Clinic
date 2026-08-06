using Microsoft.Extensions.Logging;
namespace Infrastructure.LoggerServices
{
    public class MyLogger<T> : ILogger<T>,IMyLogger where T : class
    {
        private readonly ILogger<T> _logger;

        public MyLogger(ILogger<T> logger)//, Func<ColorConsoleLoggerConfiguration> getCurrentConfig)
        {
            _logger = logger;
        }
        public IDisposable BeginScope<TState>(TState state) => default!;

        public bool IsEnabled(LogLevel logLevel)
        {
            return logLevel != LogLevel.None;
        }

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            //_logger.Log(logLevel, eventId, state, exception, formatter);
            //var x = 1;
            //x++;
            //x++;
            //throw new NotImplementedException();
        }
    }
}
