using Bookstore.Data;
using Bookstore.Common;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            var config = new LoggingConfiguration();

            Target loggingTarget;

            if (BookstoreConfiguration.GetSetting("Services/LoggingService") == "aws")
            {
                loggingTarget = new DebuggerTarget(); // AWS logging configured via NLog.config
            }
            else
            {
                loggingTarget = new DebuggerTarget();
            }

            config.AddTarget("default", loggingTarget);

            config.LoggingRules.Add(new LoggingRule("*", LogLevel.Info, loggingTarget));

            LogManager.Configuration = config;
        }
    }
}
