namespace JobPortalSystem.Domain.Shared
{
    public record ValidationError(string PropertyName, string ErrorMessage, string ErrorCode);
}