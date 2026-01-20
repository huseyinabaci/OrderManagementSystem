using Microsoft.Extensions.Logging;
using OrderManagement.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Common.Helpers
{
    /// <summary>
    /// Helper class for creating standardized service responses
    /// </summary>
    public class ServiceResponseHelper : IServiceResponseHelper, IDisposable
    {
        private readonly ILogger logger;

        private bool isDisposed;

        /// <summary>
        /// Initializes a new instance of the ServiceResponseHelper.
        /// </summary>
        /// <param name=\"loggerFactory\">The logger factory for creating loggers</param>
        public ServiceResponseHelper(ILoggerFactory loggerFactory)
        {
            logger = loggerFactory.CreateLogger<ServiceResponseHelper>();
        }

        ~ServiceResponseHelper()
        {
            Dispose(disposing: false);
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Creates an error response with data.
        /// </summary>
        public ServiceResponse<T> SetError<T>(T data, string errorMessage, int statusCode = 500, bool isLogging = false)
        {
            ErrorInfo errorInfo = new ErrorInfo(statusCode, errorMessage)
            {
                CorrelationId = Guid.NewGuid()
            };
            if (isLogging)
            {
                logger.LogError(errorMessage, errorInfo);
            }

            return new ServiceResponse<T>(data, errorInfo);
        }

        /// <summary>
        /// Creates an error response.
        /// </summary>
        public ServiceResponse SetError(string errorMessage, int statusCode = 500, bool isLogging = false)
        {
            ErrorInfo errorItem = new ErrorInfo(statusCode, errorMessage)
            {
                CorrelationId = Guid.NewGuid()
            };
            return SetError(errorItem, isLogging);
        }

        /// <summary>
        /// Creates an error response from ErrorInfo.
        /// </summary>
        public ServiceResponse SetError(ErrorInfo errorItem, bool isLogging = false)
        {
            if (errorItem?.CorrelationId == Guid.Empty)
            {
                errorItem.CorrelationId = Guid.NewGuid();
            }

            if (isLogging)
            {
                logger.LogError(errorItem?.Message, errorItem);
            }

            return new ServiceResponse(errorItem);
        }

        /// <summary>
        /// Creates an error response with data and ErrorInfo.
        /// </summary>
        public ServiceResponse<T> SetError<T>(T data, ErrorInfo errorInfo, bool isLogging = false)
        {
            if (errorInfo?.CorrelationId == Guid.Empty)
            {
                errorInfo.CorrelationId = Guid.NewGuid();
            }

            if (isLogging)
            {
                logger.LogError(errorInfo?.Message, errorInfo);
            }

            return new ServiceResponse<T>(data, errorInfo);
        }

        /// <summary>
        /// Creates a success response.
        /// </summary>
        public ServiceResponse SetSuccess()
        {
            return new ServiceResponse();
        }

        /// <summary>
        /// Creates a success response with data.
        /// </summary>
        public ServiceResponse<T> SetSuccess<T>(T data)
        {
            return new ServiceResponse<T>(data);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!isDisposed)
            {
                isDisposed = true;
                if (disposing && logger is IDisposable disposable)
                {
                    disposable?.Dispose();
                }
            }
        }
    }
}
