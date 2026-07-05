using System;

namespace ServiceLayer.ApiRes
{
    public class ApiResult
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public object? Data { get; set; }

        // Success
        public static ApiResult Success(object? data = null, string? message = null)
        {
            return new ApiResult
            {
                IsSuccess = true,
                Data = data,
                Message = message
            };
        }

        // Failure (message only)
        public static ApiResult Failure(string? message = null)
        {
            return new ApiResult
            {
                IsSuccess = false,
                Message = message
            };
        }

        // Failure (with data if needed)
        public static ApiResult Failure(object? data, string? message = null)
        {
            return new ApiResult
            {
                IsSuccess = false,
                Data = data,
                Message = message
            };
        }
    }
}