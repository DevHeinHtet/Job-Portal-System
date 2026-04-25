using JobPortalSystem.Domain.Enums;

namespace JobPortalSystem.Domain.Shared
{
    public sealed class Error
    {
        public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);
        public static readonly Error NullValue = new("Error.NullValue", "Null value was provided", ErrorType.InvalidArgument);
        public static readonly Error ValidationError = new("Error.Validation", "A validation error occurred", ErrorType.Validation);
        public static readonly Error Unauthorized = new("Error.Unauthorized", "Authentication required", ErrorType.Unauthorized);
        public static readonly Error Forbidden = new("Error.Forbidden", "Insufficient permissions", ErrorType.Forbidden);
        public static readonly Error NotFound = new("Error.NotFound", "The requested resource was not found", ErrorType.NotFound);
        public static readonly Error Conflict = new("Error.Conflict", "A concurrency conflict occurred", ErrorType.Conflict);

        public string Code { get; set; }
        public string Message { get; set; }
        public ErrorType ErrorType { get; set; }

        public Error(string code, string message, ErrorType errorType)
        {
            Code = code;
            Message = message;
            ErrorType = errorType;
        }

        public static Error Custom(string code, string message, ErrorType type = ErrorType.Failure) => new(code, message, type);

        public static implicit operator string(Error error) => error.Code;

        public override string ToString() => Code;

        public bool Equals(Error other)
        {
            if (other is null)
            {
                return false;
            }
            return other.Code == Code && other.Message == Message && other.ErrorType == ErrorType;
        }

        public override bool Equals(object obj) => obj is Error other && Equals(other);

        public static bool operator ==(Error a, Error b)
        {
            if (a is null && b is null)
            {
                return true;
            }
            if (a is null || b is null)
            {
                return false;
            }
            return a.Equals(b);
        }

        public static bool operator !=(Error a, Error b) => !(a == b);

        public override int GetHashCode()
        {
            return HashCode.Combine(Code, Message);
        }
    }
}