namespace Studify.DTOs;

// Generic wrapper for paged lists returned by the API.
public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}

// Simple message response, e.g. { "message": "Bookmark removed." }
public class MessageResponse
{
    public MessageResponse() { }
    public MessageResponse(string message) => Message = message;

    public string Message { get; set; } = string.Empty;
}
