using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Common.Models
{
    /// <summary>
    /// Contains error information for failed service operations
    /// </summary>
    public class ErrorInfo
    {
        /// <summary>
        /// Gets or sets the error code
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Gets or sets the correlation identifier for tracing
        /// </summary>
        public Guid CorrelationId { get; set; }

        /// <summary>
        /// Gets or sets detailed error information
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// Gets or sets the error message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Gets or sets the validation errors if any
        /// </summary>
        public IEnumerable<ValidationErrorInfo> ValidationErrors { get; set; }

        /// <summary>
        /// Initializes a new error info.
        /// </summary>
        public ErrorInfo()
        {
        }

        /// <summary>
        /// Initializes a new error info with message.
        /// </summary>
        public ErrorInfo(string message)
        {
            Message = message;
        }

        /// <summary>
        /// Initializes a new error info with message and correlation ID.
        /// </summary>
        public ErrorInfo(string message, Guid correlationId)
        {
            Message = message;
            CorrelationId = correlationId;
        }

        /// <summary>
        /// Initializes a new error info with code.
        /// </summary>
        public ErrorInfo(int code)
        {
            Code = code;
        }

        /// <summary>
        /// Initializes a new error info with code and message.
        /// </summary>
        public ErrorInfo(int code, string message)
            : this(message)
        {
            Code = code;
        }

        /// <summary>
        /// Initializes a new error info with message and details.
        /// </summary>
        public ErrorInfo(string message, string details)
            : this(message)
        {
            Details = details;
        }

        /// <summary>
        /// Initializes a new error info with code, message and details.
        /// </summary>
        public ErrorInfo(int code, string message, string details)
            : this(message, details)
        {
            Code = code;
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
                return Equals((ErrorInfo)obj);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CorrelationId, Code, Message, Details, ValidationErrors);
        }

        protected bool Equals(ErrorInfo other)
        {
            if (other != null && CorrelationId.Equals(other.CorrelationId) && Code == other.Code && Message == other.Message && Details == other.Details)
            {
                return Equals(ValidationErrors, other.ValidationErrors);
            }

            return false;
        }
    }
}
