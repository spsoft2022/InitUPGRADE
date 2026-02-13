namespace operations.vehicleinspection.com.Interfaces
{
    public interface ILog
    {
        /// <summary>
        /// This method used for log the message with Info level
        /// </summary>
        /// <param name="message">Message to be logged</param>
        void Information(string message);

        /// <summary>
        /// This method used for log the message with Warn level
        /// </summary>
        /// <param name="message">Message to be logged</param>
        void Warning(string message);

        /// <summary>
        /// This method used for log the message with Debug level
        /// </summary>
        /// <param name="message">Message to be logged</param>
        void Debug(string message);

        /// <summary>
        /// This method used for log the message with Error level
        /// </summary>
        /// <param name="message">Message to be logged</param>
        void Error(string message);
    }
}
