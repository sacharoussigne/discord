namespace Discord.Errors;

public sealed class ApiException : Exception
{
    public int StatusCode { get; }
    public string Title { get; }
    public string Code { get; }

    public ApiException(int statusCode, string title, string code, string? detail = null) : base(detail)
    {
        StatusCode = statusCode;
        Title = title;
        Code = code;
    }
}

