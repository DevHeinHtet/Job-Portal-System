namespace JobPortalSystem.Domain.Shared
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public Error Error { get; }
        public List<ValidationError> ValidationErrors { get; set; } = new();

        protected Result(bool isSuccess, Error error)
        {
            if (isSuccess && error != Error.None)
                throw new InvalidOperationException("Successful result shouldn't have an error");
            if (!isSuccess && error == Error.None)
                throw new InvalidOperationException("Failed result must have an error");

            IsSuccess = isSuccess;
            Error = error;
        }

        public static Result Success() => new(true, Error.None);
        public static Result<T> Success<T>(T value) => new(value, true, Error.None);

        public static Result Failure(Error error) => new(false, error);
        public static Result<T> Failure<T>(Error error) => new(default, false, error);

        public static Result ValidationFailure(List<ValidationError> validationErrors)
        {
            return new(false, Error.ValidationError) { ValidationErrors = validationErrors };
        }

        public static implicit operator Result(Error error) => Failure(error);
    }
}
