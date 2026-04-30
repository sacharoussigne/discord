namespace Discord.Errors;

public static class ErrorCodes
{
    public const string Unauthorized = "UNAUTHORIZED";
    public const string Forbidden = "FORBIDDEN";
    public const string NotFound = "NOT_FOUND";
    public const string BadRequest = "BAD_REQUEST";
    public const string InternalError = "INTERNAL_ERROR";

    public static class Auth
    {
        public const string UserAlreadyExists = "AUTH_USER_ALREADY_EXISTS";
        public const string InvalidCredentials = "AUTH_INVALID_CREDENTIALS";
        public const string RefreshTokenInvalid = "AUTH_REFRESH_TOKEN_INVALID";
        public const string RefreshTokenNotFound = "AUTH_REFRESH_TOKEN_NOT_FOUND";
    }

    public static class Servers
    {
        public const string ServerNotFound = "SERVER_NOT_FOUND";
        public const string CategoryNotFound = "CATEGORY_NOT_FOUND";
        public const string ChannelNotFound = "CHANNEL_NOT_FOUND";
        public const string MessageNotFound = "MESSAGE_NOT_FOUND";
        public const string UserNotFound = "USER_NOT_FOUND";
        public const string NotOwner = "SERVER_NOT_OWNER";
        public const string NotMember = "SERVER_NOT_MEMBER";
        public const string InvalidImage = "SERVER_INVALID_IMAGE";
        public const string ImageTooLarge = "SERVER_IMAGE_TOO_LARGE";
    }
}

