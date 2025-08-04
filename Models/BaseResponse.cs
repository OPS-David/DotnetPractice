using System.Collections.Generic;
using System.Net;
using System; // For Math.Ceiling in pagination constructor if used

public class BaseResponse<T>
{
    public int StatusCode { get; set; }
    public string Message { get; set; }
    public T Data { get; set; } // This can be null for responses without data

    // --- Pagination properties (keep these if you added them) ---
    public int? TotalCount { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
    public int? TotalPages { get; set; }
    public bool? HasNextPage { get; set; }
    // --- End Pagination properties ---

    // 1. Existing 3-argument constructor (for success with data)
    public BaseResponse(int statusCode, string message, T data)
    {
        StatusCode = statusCode;
        Message = message;
        Data = data;
    }

    // --- NEW CONSTRUCTOR: Add this to handle 2-argument calls ---
    public BaseResponse(int statusCode, string message)
    {
        StatusCode = statusCode;
        Message = message;
        Data = default(T); // Explicitly set Data to its default value (null for reference types)
    }

    // 2. Existing Pagination-specific constructor (if you have it, as provided previously)
    public BaseResponse(
        int statusCode,
        string message,
        T data,
        int totalCount,
        int pageNumber,
        int pageSize)
    {
        StatusCode = statusCode;
        Message = message;
        Data = data;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        HasNextPage = pageNumber * pageSize < totalCount;
    }
}