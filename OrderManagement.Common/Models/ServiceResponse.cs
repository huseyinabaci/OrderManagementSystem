using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Common.Models
{
    /// <summary>
    /// Generic service response wrapper for API operations
    /// </summary>
    public class ServiceResponse
    {
        /// <summary>
        /// Gets or sets the error information if the operation failed
        /// </summary>
        public ErrorInfo Error { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the operation was successful
        /// </summary>
        public bool IsSuccessful { get; set; }

        /// <summary>
        /// Initializes a new service response.
        /// </summary>
        public ServiceResponse(bool isSuccessful = true)
        {
            IsSuccessful = isSuccessful;
        }

        /// <summary>
        /// Initializes a new service response with error.
        /// </summary>
        public ServiceResponse(ErrorInfo error, bool isSuccessful = false)
        {
            Error = error;
            IsSuccessful = isSuccessful;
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
                return Equals((ServiceResponse)obj);
            }

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(IsSuccessful, Error);
        }

        protected bool Equals(ServiceResponse other)
        {
            if (IsSuccessful == other?.IsSuccessful)
            {
                return Equals(Error, other?.Error);
            }

            return false;
        }
    }
    /// <summary>
    /// Generic service response with result data.
    /// </summary>
    /// <typeparam name="TResult">Result type.</typeparam>
    public sealed class ServiceResponse<TResult> : ServiceResponse
    {
        public TResult Result { get; set; }

        /// <summary>
        /// Initializes a new service response with result.
        /// </summary>
        public ServiceResponse(TResult result, bool isSuccessful = true)
            : base(isSuccessful)
        {
            Result = result;
        }

        /// <summary>
        /// Initializes a new service response with result and error.
        /// </summary>
        public ServiceResponse(TResult result, ErrorInfo error, bool isSuccessful = false)
            : base(error, isSuccessful)
        {
            Result = result;
        }

        public override bool Equals(object obj)
        {
            if (this != obj)
            {
                if (obj is ServiceResponse<TResult> other)
                {
                    return Equals(other);
                }

                return false;
            }

            return true;
        }

        public override int GetHashCode()
        {
            return EqualityComparer<TResult>.Default.GetHashCode(Result);
        }

        private bool Equals(ServiceResponse<TResult> other)
        {
            return EqualityComparer<TResult>.Default.Equals(Result, other.Result);
        }
    }
}
