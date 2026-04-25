using ApplicationException = JobPortalSystem.Domain.Exceptions.ApplicationException;

namespace JobPortalSystem.Application.Exceptions
{
    public class ValidationException : ApplicationException
    {
        public IReadOnlyDictionary<string, string[]> ErrorsDictionary { get; }

        public ValidationException(IReadOnlyDictionary<string, string[]> errorsDictionary)
            : base("Validation Failure", "One or more validation errors occured.")
        {
            ErrorsDictionary = errorsDictionary;
        }
    }
}
