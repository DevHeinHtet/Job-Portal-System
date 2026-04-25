namespace JobPortalSystem.Domain.Shared
{
    public class Result<T> : Result
    {
        private readonly T _value;
        public T Value => IsSuccess
            ? _value : throw new InvalidOperationException("Cannot access value of failed result");

        protected internal Result(T value, bool isSuccess, Error error)
            : base(isSuccess, error)
        {
            _value = value;
        }

        public static implicit operator Result<T>(T value) => Success(value);
        public static implicit operator Result<T>(Error error) => Failure<T>(error);
    }
}