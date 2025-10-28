using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using RehabilitasyonRandevuSistemi.Models.Enums;

namespace RehabilitasyonRandevuSistemi.Middleware;

/// <summary>
/// 🛡️ Enhanced Global Exception Handling Middleware - Senior Developer Standard
/// </summary>
public class EnhancedExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<EnhancedExceptionHandlerMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public EnhancedExceptionHandlerMiddleware(
        RequestDelegate next, 
        ILogger<EnhancedExceptionHandlerMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred. Request: {RequestPath}", context.Request.Path);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // Response başladıysa header değiştirme
        if (!context.Response.HasStarted)
        {
            context.Response.ContentType = "application/json";
        }

        var response = new ErrorResponse();
        var isApiRequest = context.Request.Path.StartsWithSegments("/api");

        switch (exception)
        {
            case UnauthorizedAccessException:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.Unauthorized,
                    Message = "Yetkisiz erişim. Lütfen giriş yapın.",
                    ErrorCode = "UNAUTHORIZED_ACCESS",
                    Details = _environment.IsDevelopment() ? exception.Message : null
                };
                break;

            case ArgumentNullException argEx:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "Gerekli parametre eksik.",
                    ErrorCode = "MISSING_PARAMETER",
                    Details = _environment.IsDevelopment() ? argEx.Message : null
                };
                break;

            case ArgumentException argEx:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "Geçersiz parametre değeri.",
                    ErrorCode = "INVALID_PARAMETER",
                    Details = _environment.IsDevelopment() ? argEx.Message : null
                };
                break;

            case DbUpdateConcurrencyException:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.Conflict,
                    Message = "Veri başka bir kullanıcı tarafından değiştirilmiş. Lütfen sayfayı yenileyin.",
                    ErrorCode = "CONCURRENCY_CONFLICT",
                    Details = _environment.IsDevelopment() ? exception.Message : null
                };
                break;

            case DbUpdateException dbEx:
                response = HandleDatabaseException(dbEx);
                break;

            case SqlException sqlEx:
                response = HandleSqlException(sqlEx);
                break;

            case TimeoutException:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.RequestTimeout,
                    Message = "İşlem zaman aşımına uğradı. Lütfen tekrar deneyin.",
                    ErrorCode = "TIMEOUT",
                    Details = _environment.IsDevelopment() ? exception.Message : null
                };
                break;

            case NotImplementedException:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.NotImplemented,
                    Message = "Bu özellik henüz geliştirilmedi.",
                    ErrorCode = "NOT_IMPLEMENTED",
                    Details = _environment.IsDevelopment() ? exception.Message : null
                };
                break;

            default:
                response = new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Message = "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin.",
                    ErrorCode = "INTERNAL_SERVER_ERROR",
                    Details = _environment.IsDevelopment() ? exception.ToString() : null
                };
                break;
        }

        context.Response.StatusCode = response.StatusCode;

        if (isApiRequest)
        {
            var apiResponse = new
            {
                success = false,
                message = response.Message,
                errorCode = response.ErrorCode,
                details = response.Details,
                timestamp = DateTime.UtcNow,
                path = context.Request.Path,
                method = context.Request.Method
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(apiResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
        }
        else
        {
            // Web sayfası için hata sayfasına yönlendir
            context.Response.Redirect($"/Error?statusCode={response.StatusCode}&message={Uri.EscapeDataString(response.Message)}");
        }
    }

    private ErrorResponse HandleDatabaseException(DbUpdateException dbEx)
    {
        var innerException = dbEx.InnerException as SqlException;
        if (innerException != null)
        {
            return HandleSqlException(innerException);
        }

        return new ErrorResponse
        {
            StatusCode = (int)HttpStatusCode.BadRequest,
            Message = "Veritabanı işlemi başarısız oldu.",
            ErrorCode = "DATABASE_ERROR",
            Details = _environment.IsDevelopment() ? dbEx.Message : null
        };
    }

    private ErrorResponse HandleSqlException(SqlException sqlEx)
    {
        return sqlEx.Number switch
        {
            2 => new ErrorResponse
            {
                StatusCode = (int)HttpStatusCode.ServiceUnavailable,
                Message = "Veritabanı bağlantısı kurulamadı. Lütfen daha sonra tekrar deneyin.",
                ErrorCode = "DATABASE_CONNECTION_ERROR",
                Details = _environment.IsDevelopment() ? sqlEx.Message : null
            },
            547 => new ErrorResponse
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = "Bu kayıt başka kayıtlarla ilişkili olduğu için silinemez.",
                ErrorCode = "FOREIGN_KEY_CONSTRAINT",
                Details = _environment.IsDevelopment() ? sqlEx.Message : null
            },
            2601 or 2627 => new ErrorResponse
            {
                StatusCode = (int)HttpStatusCode.Conflict,
                Message = "Bu bilgiler zaten sistemde mevcut.",
                ErrorCode = "DUPLICATE_ENTRY",
                Details = _environment.IsDevelopment() ? sqlEx.Message : null
            },
            _ => new ErrorResponse
            {
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Message = "Veritabanı hatası oluştu.",
                ErrorCode = "SQL_ERROR",
                Details = _environment.IsDevelopment() ? sqlEx.Message : null
            }
        };
    }
}

/// <summary>
/// 📋 Error response model - Senior Developer Standard
/// </summary>
public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public string ErrorCode { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
