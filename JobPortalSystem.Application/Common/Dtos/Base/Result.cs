namespace JobPortalSystem.Application.Common.Dtos.Base;

public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T Data { get; set; }
    public string ErrorMessage { get; set; }
    public List<string> ValidationErrors { get; set; } = new();

    public static Result<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public static Result<T> Failure(string error) => new() { IsSuccess = false, ErrorMessage = error };
    public static Result<T> ValidationFailure(List<string> errors) =>
        new() { IsSuccess = false, ValidationErrors = errors };
}
