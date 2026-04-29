namespace Discord.Errors;

public sealed class ApiException : Exception
{
    public int StatusCode { get; }
    public string Title { get; }

    public ApiException(int statusCode, string title, string? detail = null) : base(detail)
    {
        StatusCode = statusCode;
        Title = title;
    }
}

