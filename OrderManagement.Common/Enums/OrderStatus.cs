using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Common.Enums
{
    /// <summary>
    /// Enumeration of possible order statuses
    /// </summary>
    public enum OrderStatus
    {
        /// <summary>
        /// Order is pending and awaiting processing
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Order is currently being processed
        /// </summary>
        Processing = 1,

        /// <summary>
        /// Order has been successfully completed
        /// </summary>
        Completed = 2,

        /// <summary>
        /// Order processing has failed
        /// </summary>
        Failed = 3
    }
}
