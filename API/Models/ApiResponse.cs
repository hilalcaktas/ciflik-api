namespace API.Models
{
    public class ApiResponse
    {
        public string Message { get; set; } = string.Empty;

        public static ApiResponse Fail(string error)
            => new() { Message = error };
    }
}