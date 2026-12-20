

namespace API.Errors
{
    public class ApiErrorResponse(int statusCode, string message , string? details )
    {
        public int StatusCode { get; set; }= statusCode;
        public string Message { get; set; }= message;

        public String? Details { get; set; } = details; //made optional bcz we want to return only in development mode and not in production mode
    }
}