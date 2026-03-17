namespace MIS_Core_API.Utilities
{
    public class ServiceResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
    }

    public class ServiceResponse<T>
    {
        public bool Success { get; set; }
        public int Status { get; set; }
        public T? Data { get; set; }
        public string? Message { get; set; }
    }
}