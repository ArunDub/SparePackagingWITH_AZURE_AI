namespace SparePackaging.WebApp.Models.Common
{
    public class ApiResponse<T>
    {
        public T? Data { get; set; }
        public int StatusCode { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? Description { get; set; }
    }
}
