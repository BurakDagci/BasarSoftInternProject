namespace BasarSoftIntern.Responses
{
    public class ApiResponse<T>
    {
        public T Data { get; private set; }
        public int StatusCode { get; private set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public bool IsSuccess { get; private set; }

        public List<string> Errors { get; private set; }

        public int? TotalRecords { get; private set; }

        public static ApiResponse<T> Success(T data, int statusCode)
        {
            return new ApiResponse<T> { Data = data, StatusCode = statusCode, IsSuccess = true };
        }
        public static ApiResponse<T> Success(int statusCode)
        {
            return new ApiResponse<T> { Data = default(T), StatusCode = statusCode, IsSuccess = true };
        }

        public static ApiResponse<T> Success(T data, int statusCode, int totalRecords)
        {
            return new ApiResponse<T> { Data = data, StatusCode = statusCode, IsSuccess = true, TotalRecords = totalRecords };
        }

        public static ApiResponse<T> Fail(string error, int statusCode)
        {
            return new ApiResponse<T> { Errors = new List<string> { error }, StatusCode = statusCode, IsSuccess = false };
        }
    }
}