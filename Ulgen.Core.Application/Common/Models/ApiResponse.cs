namespace Ulgen.Core.Application.Common.Models
{
    public record ApiResponse<T>(
        T? Data,
        bool IsSuccess,
        string? Message,
        List<string>? Errors = null)
    {
        public static ApiResponse<T> Success(T data, string message = "Operation completed successfully.")
            => new(data, true, message);
        public static ApiResponse<T> Failure(List<string> errors, string message = "Operation failed.")
            => new(default, false, message, errors);
        public static ApiResponse<T> Failure(string error, string message = "Operation failed.")
            => new(default, false, message, new List<string> { error });
    }
}