namespace OrderManagement.Common.Settings
{
    /// <summary>
    /// Configuration settings for background worker services
    /// </summary>
    public class WorkerSettings
    {
        /// <summary>
        /// Configuration section name in appsettings.json
        /// </summary>
        public const string SectionName = "WorkerSettings";

        /// <summary>
        /// Interval in milliseconds for polling outbox messages. Default: 5000ms
        /// </summary>
        public int OutboxPollingIntervalMs { get; set; } = 5000;

        /// <summary>
        /// Delay in milliseconds to simulate order processing. Default: 2000ms
        /// </summary>
        public int OrderProcessingDelayMs { get; set; } = 2000;
    }
}
