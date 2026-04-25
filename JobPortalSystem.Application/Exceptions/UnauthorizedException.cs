using ApplicationException = JobPortalSystem.Domain.Exceptions.ApplicationException;

namespace JobPortalSystem.Application.Exceptions
{
    public class UnauthorizedException : ApplicationException
    {
        public UnauthorizedException(string message)
            : base("Authorization Failure", message)
        {
        }
    }
}
