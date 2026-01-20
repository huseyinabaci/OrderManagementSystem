using OrderManagement.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Common.Helpers
{
    /// <summary>
    /// Interface for creating standardized service responses
    /// </summary>
    public interface IServiceResponseHelper
    {
        /// <summary>
        /// Creates a success response.
        /// </summary>
        /// <returns>A successful service response</returns>
        ServiceResponse SetSuccess();

        /// <summary>
        /// Creates a success response with data.
        /// </summary>
        /// <typeparam name=\"T\">The type of data being returned</typeparam>
        /// <param name=\"data\">The data to return</param>
        /// <returns>A successful service response with data</returns>
        ServiceResponse<T> SetSuccess<T>(T data);

        /// <summary>
        /// Creates an error response with data.
        /// </summary>
        /// <typeparam name=\"T\">The type of data being returned</typeparam>
        /// <param name=\"data\">The data to return</param>
        /// <param name=\"errorMessage\">The error message</param>
        /// <param name=\"statusCode\">The HTTP status code</param>
        /// <param name=\"isLogging\">Whether to log the error</param>
        /// <returns>An error service response with data</returns>
        ServiceResponse<T> SetError<T>(T data, string errorMessage, int statusCode = 500, bool isLogging = false);

        /// <summary>
        /// Creates an error response.
        /// </summary>
        /// <param name=\"errorMessage\">The error message</param>
        /// <param name=\"statusCode\">The HTTP status code</param>
        /// <param name=\"isLogging\">Whether to log the error</param>
        /// <returns>An error service response</returns>
        ServiceResponse SetError(string errorMessage, int statusCode = 500, bool isLogging = false);

        /// <summary>
        /// Creates an error response from ErrorInfo.
        /// </summary>
        /// <param name=\"errorItem\">The error information object</param>
        /// <param name=\"isLogging\">Whether to log the error</param>
        /// <returns>An error service response</returns>
        ServiceResponse SetError(ErrorInfo errorItem, bool isLogging = false);

        /// <summary>
        /// Creates an error response with data and ErrorInfo.
        /// </summary>
        /// <typeparam name=\"T\">The type of data being returned</typeparam>
        /// <param name=\"data\">The data to return</param>
        /// <param name=\"errorInfo\">The error information object</param>
        /// <param name=\"isLogging\">Whether to log the error</param>
        /// <returns>An error service response with data</returns>
        ServiceResponse<T> SetError<T>(T data, ErrorInfo errorInfo, bool isLogging = false);
    }
}
