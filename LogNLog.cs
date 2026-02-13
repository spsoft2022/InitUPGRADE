//using app.vehicleinspection.com.Interfaces;
using NLog;
using VehicleInspection.ILog;

namespace VehicleInspection.LogNLog
{
    public class LogNLog : VehicleInspection.ILog.ILog
    {
        /// <summary>
        /// This variable used to intialize with current class logger
        /// </summary>
        private static readonly ILogger logger = LogManager.GetCurrentClassLogger();

        public LogNLog()
        {
        }

        /// <summary>
        /// This method used for log the message with Info level
        /// </summary>
        /// <param name="message">Message to log</param>
        public void Information(string message)
        {
            logger.Info(message);
        }

        /// <summary>
        /// This method used for log the message with Warn level
        /// </summary>
        /// <param name="message">Message to log</param>
        public void Warning(string message)
        {
            logger.Warn(message);
        }

        /// <summary>
        /// This method used for log the message with Debug level
        /// </summary>
        /// <param name="message">Message to log</param>
        public void Debug(string message)
        {
            logger.Debug(message);
        }

        /// <summary>
        /// This method used for log the message with Error level
        /// </summary>
        /// <param name="message">Message to log</param>
        public void Error(string message)
        {
            logger.Error(message);
        }
    }
}