using Microsoft.Extensions.Logging;

namespace Ample.Logging;

public static class LoggingExtensions
{

#pragma warning disable CA2254 // Template should be a static expression

    extension<T>(ILogger<T> logger)
    {
        #region Trace

        /// <summary>
        /// Formats and writes the Trace log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        public void Trace(string? message)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, message);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        public void Trace(Exception? exception, string? message)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, exception, message);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Trace<T1>(string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Trace<T1>(Exception? exception, string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, exception, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Trace<T1, T2>(string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Trace<T1, T2>(Exception? exception, string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, exception, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Trace<T1, T2, T3>(string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Trace<T1, T2, T3>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, exception, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Trace<T1, T2, T3, T4>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Trace<T1, T2, T3, T4>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, exception, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Trace<T1, T2, T3, T4, T5>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Trace<T1, T2, T3, T4, T5>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, exception, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Trace<T1, T2, T3, T4, T5, T6>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Trace<T1, T2, T3, T4, T5, T6>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Trace<T1, T2, T3, T4, T5, T6, T7>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Trace<T1, T2, T3, T4, T5, T6, T7>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Trace<T1, T2, T3, T4, T5, T6, T7, T8>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Trace<T1, T2, T3, T4, T5, T6, T7, T8>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Trace))
            {
                logger.Log(LogLevel.Trace, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        #endregion

        #region Debug

        /// <summary>
        /// Formats and writes the Debug log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        public void Debug(string? message)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, message);
            }
        }

        /// <summary>
        /// Formats and writes the Debug log message with the exception details.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        public void Debug(Exception? exception, string? message)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, exception, message);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Debug<T1>(string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Debug<T1>(Exception? exception, string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, exception, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Debug<T1, T2>(string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Debug<T1, T2>(Exception? exception, string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, exception, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Debug<T1, T2, T3>(string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Debug<T1, T2, T3>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, exception, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Debug<T1, T2, T3, T4>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Debug<T1, T2, T3, T4>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, exception, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Debug<T1, T2, T3, T4, T5>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Debug<T1, T2, T3, T4, T5>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, exception, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Debug<T1, T2, T3, T4, T5, T6>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Debug<T1, T2, T3, T4, T5, T6>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Debug<T1, T2, T3, T4, T5, T6, T7>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Debug<T1, T2, T3, T4, T5, T6, T7>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Debug<T1, T2, T3, T4, T5, T6, T7, T8>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Debug<T1, T2, T3, T4, T5, T6, T7, T8>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Debug))
            {
                logger.Log(LogLevel.Debug, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        #endregion

        #region Information

        /// <summary>
        /// Formats and writes the Information log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        public void Information(string? message)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, message);
            }
        }

        /// <summary>
        /// Formats and writes the Information log message with the exception details.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        public void Information(Exception? exception, string? message)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, exception, message);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Information<T1>(string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Information<T1>(Exception? exception, string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, exception, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Information<T1, T2>(string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Information<T1, T2>(Exception? exception, string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, exception, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Information<T1, T2, T3>(string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Information<T1, T2, T3>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, exception, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Information<T1, T2, T3, T4>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Information<T1, T2, T3, T4>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, exception, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Information<T1, T2, T3, T4, T5>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Information<T1, T2, T3, T4, T5>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, exception, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Information<T1, T2, T3, T4, T5, T6>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Information<T1, T2, T3, T4, T5, T6>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Information<T1, T2, T3, T4, T5, T6, T7>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Information<T1, T2, T3, T4, T5, T6, T7>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Information<T1, T2, T3, T4, T5, T6, T7, T8>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Information<T1, T2, T3, T4, T5, T6, T7, T8>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Information))
            {
                logger.Log(LogLevel.Information, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        #endregion

        #region Warning

        /// <summary>
        /// Formats and writes the Warning log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        public void Warning(string? message)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, message);
            }
        }

        /// <summary>
        /// Formats and writes the Warning log message with the exception details.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        public void Warning(Exception? exception, string? message)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, exception, message);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Warning<T1>(string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Warning<T1>(Exception? exception, string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, exception, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Warning<T1, T2>(string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Warning<T1, T2>(Exception? exception, string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, exception, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Warning<T1, T2, T3>(string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Warning<T1, T2, T3>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, exception, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Warning<T1, T2, T3, T4>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Warning<T1, T2, T3, T4>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, exception, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Warning<T1, T2, T3, T4, T5>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Warning<T1, T2, T3, T4, T5>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, exception, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Warning<T1, T2, T3, T4, T5, T6>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Warning<T1, T2, T3, T4, T5, T6>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Warning<T1, T2, T3, T4, T5, T6, T7>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Warning<T1, T2, T3, T4, T5, T6, T7>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Warning<T1, T2, T3, T4, T5, T6, T7, T8>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Warning<T1, T2, T3, T4, T5, T6, T7, T8>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.Log(LogLevel.Warning, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        #endregion

        #region Error

        /// <summary>
        /// Formats and writes the Error log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        public void Error(string? message)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, message);
            }
        }

        /// <summary>
        /// Formats and writes the Error log message with the exception details.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        public void Error(Exception? exception, string? message)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, exception, message);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Error<T1>(string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Error<T1>(Exception? exception, string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, exception, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Error<T1, T2>(string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Error<T1, T2>(Exception? exception, string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, exception, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Error<T1, T2, T3>(string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Error<T1, T2, T3>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, exception, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Error<T1, T2, T3, T4>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Error<T1, T2, T3, T4>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, exception, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Error<T1, T2, T3, T4, T5>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Error<T1, T2, T3, T4, T5>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, exception, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Error<T1, T2, T3, T4, T5, T6>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Error<T1, T2, T3, T4, T5, T6>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Error<T1, T2, T3, T4, T5, T6, T7>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Error<T1, T2, T3, T4, T5, T6, T7>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Error<T1, T2, T3, T4, T5, T6, T7, T8>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Error<T1, T2, T3, T4, T5, T6, T7, T8>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.Log(LogLevel.Error, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        #endregion

        #region Critical

        /// <summary>
        /// Formats and writes the Critical log message.
        /// </summary>
        /// <param name="message">The message to write.</param>
        public void Critical(string? message)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, message);
            }
        }

        /// <summary>
        /// Formats and writes the Critical log message with the exception details.
        /// </summary>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        public void Critical(Exception? exception, string? message)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, exception, message);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Critical<T1>(string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 1 argument.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        public void Critical<T1>(Exception? exception, string? message, in T1 arg1)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, exception, message, [arg1]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Critical<T1, T2>(string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 2 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        public void Critical<T1, T2>(Exception? exception, string? message, in T1 arg1, in T2 arg2)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, exception, message, [arg1, arg2]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Critical<T1, T2, T3>(string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 3 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        public void Critical<T1, T2, T3>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, exception, message, [arg1, arg2, arg3]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Critical<T1, T2, T3, T4>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 4 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        public void Critical<T1, T2, T3, T4>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, exception, message, [arg1, arg2, arg3, arg4]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Critical<T1, T2, T3, T4, T5>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 5 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        public void Critical<T1, T2, T3, T4, T5>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, exception, message, [arg1, arg2, arg3, arg4, arg5]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Critical<T1, T2, T3, T4, T5, T6>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 6 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        public void Critical<T1, T2, T3, T4, T5, T6>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Critical<T1, T2, T3, T4, T5, T6, T7>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 7 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        public void Critical<T1, T2, T3, T4, T5, T6, T7>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Critical<T1, T2, T3, T4, T5, T6, T7, T8>(string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        /// <summary>
        /// Formats and writes the Trace log message with the exception details and 8 arguments.
        /// </summary>
        /// <typeparam name="T1">The type of argument 1</typeparam>
        /// <typeparam name="T2">The type of argument 2</typeparam>
        /// <typeparam name="T3">The type of argument 3</typeparam>
        /// <typeparam name="T4">The type of argument 4</typeparam>
        /// <typeparam name="T5">The type of argument 5</typeparam>
        /// <typeparam name="T6">The type of argument 6</typeparam>
        /// <typeparam name="T7">The type of argument 7</typeparam>
        /// <typeparam name="T8">The type of argument 8</typeparam>
        /// <param name="exception">The exception to log.</param>
        /// <param name="message">The message to write.</param>
        /// <param name="arg1">The argument 1 to substitute.</param>
        /// <param name="arg2">The argument 2 to substitute.</param>
        /// <param name="arg3">The argument 3 to substitute.</param>
        /// <param name="arg4">The argument 4 to substitute.</param>
        /// <param name="arg5">The argument 5 to substitute.</param>
        /// <param name="arg6">The argument 6 to substitute.</param>
        /// <param name="arg7">The argument 7 to substitute.</param>
        /// <param name="arg8">The argument 8 to substitute.</param>
        public void Critical<T1, T2, T3, T4, T5, T6, T7, T8>(Exception? exception, string? message, in T1 arg1, in T2 arg2, in T3 arg3, in T4 arg4, in T5 arg5, in T6 arg6, in T7 arg7, in T8 arg8)
        {
            if (logger.IsEnabled(LogLevel.Critical))
            {
                logger.Log(LogLevel.Critical, exception, message, [arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8]);
            }
        }

        #endregion

    }

#pragma warning restore CA2254 // Template should be a static expression

}