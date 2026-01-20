using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Common.Models
{
    /// <summary>
    /// Contains validation error information for a specific field or rule
    /// </summary>
    public class ValidationErrorInfo
    {
        /// <summary>
        /// Gets or sets the validation error message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Initializes a new validation error info.
        /// </summary>
        public ValidationErrorInfo()
        {
        }

        /// <summary>
        /// Initializes a new validation error info with message.
        /// </summary>
        public ValidationErrorInfo(string message)
        {
            Message = message;
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (this == obj)
            {
                return true;
            }

            if (obj.GetType() == GetType())
            {
                return Equals((ValidationErrorInfo)obj);
            }

            return false;
        }

        public override int GetHashCode()
        {
            if (Message == null)
            {
                return 0;
            }

            return Message.GetHashCode();
        }

        protected bool Equals(ValidationErrorInfo other)
        {
            if (other != null)
            {
                return Message == other.Message;
            }

            return false;
        }
    }
}
