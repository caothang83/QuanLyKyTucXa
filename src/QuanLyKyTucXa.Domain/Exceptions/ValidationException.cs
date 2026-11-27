namespace QuanLyKyTucXa.Domain.Exceptions;

public class ValidationException : DomainException
{
    public IReadOnlyDictionary<string, string> Errors { get; }

    public ValidationException(string message)
        : base("VALIDATION_ERROR", message)
    {
        Errors = new Dictionary<string, string>();
    }

    public ValidationException(string message, IDictionary<string, string> errors)
        : base("VALIDATION_ERROR", message)
    {
        Errors = new Dictionary<string, string>(errors);
    }
}
