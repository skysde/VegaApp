namespace RehabilitasyonRandevuSistemi.Models.Common;

/// <summary>
/// 🎯 Result pattern implementation - Generic success/failure result
/// </summary>
/// <typeparam name="T">Result data type</typeparam>
public class Result<T>
{
    /// <summary>
    /// Success status
    /// </summary>
    public bool IsSuccess { get; private set; }

    /// <summary>
    /// Failure status
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Result data
    /// </summary>
    public T? Data { get; private set; }

    /// <summary>
    /// Error message
    /// </summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>
    /// Error code
    /// </summary>
    public string? ErrorCode { get; private set; }

    /// <summary>
    /// Exception details
    /// </summary>
    public Exception? Exception { get; private set; }

    private Result(bool isSuccess, T? data, string? errorMessage, string? errorCode, Exception? exception)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
        ErrorCode = errorCode;
        Exception = exception;
    }

    /// <summary>
    /// Create success result
    /// </summary>
    public static Result<T> Success(T data)
    {
        return new Result<T>(true, data, null, null, null);
    }

    /// <summary>
    /// Create success result without data
    /// </summary>
    public static Result<T> Success()
    {
        return new Result<T>(true, default(T), null, null, null);
    }

    /// <summary>
    /// Create failure result
    /// </summary>
    public static Result<T> Failure(string errorMessage, string? errorCode = null)
    {
        return new Result<T>(false, default(T), errorMessage, errorCode, null);
    }

    /// <summary>
    /// Create failure result with exception
    /// </summary>
    public static Result<T> Failure(string errorMessage, Exception exception, string? errorCode = null)
    {
        return new Result<T>(false, default(T), errorMessage, errorCode, exception);
    }

    /// <summary>
    /// Create failure result from exception
    /// </summary>
    public static Result<T> Failure(Exception exception, string? errorCode = null)
    {
        return new Result<T>(false, default(T), exception.Message, errorCode, exception);
    }

    /// <summary>
    /// Implicit conversion to bool
    /// </summary>
    public static implicit operator bool(Result<T> result)
    {
        return result.IsSuccess;
    }

    /// <summary>
    /// Implicit conversion to T
    /// </summary>
    public static implicit operator T?(Result<T> result)
    {
        return result.Data;
    }
}

/// <summary>
/// 🎯 Non-generic Result for operations without return data
/// </summary>
public class Result
{
    /// <summary>
    /// Success status
    /// </summary>
    public bool IsSuccess { get; private set; }

    /// <summary>
    /// Failure status
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Error message
    /// </summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>
    /// Error code
    /// </summary>
    public string? ErrorCode { get; private set; }

    /// <summary>
    /// Exception details
    /// </summary>
    public Exception? Exception { get; private set; }

    private Result(bool isSuccess, string? errorMessage, string? errorCode, Exception? exception)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        ErrorCode = errorCode;
        Exception = exception;
    }

    /// <summary>
    /// Create success result
    /// </summary>
    public static Result Success()
    {
        return new Result(true, null, null, null);
    }

    /// <summary>
    /// Create failure result
    /// </summary>
    public static Result Failure(string errorMessage, string? errorCode = null)
    {
        return new Result(false, errorMessage, errorCode, null);
    }

    /// <summary>
    /// Create failure result with exception
    /// </summary>
    public static Result Failure(string errorMessage, Exception exception, string? errorCode = null)
    {
        return new Result(false, errorMessage, errorCode, exception);
    }

    /// <summary>
    /// Create failure result from exception
    /// </summary>
    public static Result Failure(Exception exception, string? errorCode = null)
    {
        return new Result(false, exception.Message, errorCode, exception);
    }

    /// <summary>
    /// Implicit conversion to bool
    /// </summary>
    public static implicit operator bool(Result result)
    {
        return result.IsSuccess;
    }
}
