using FluentValidation.Results;

namespace Infrastructure;

public class InvalidRequestException : Exception
{
    public List<ValidationFailure> Failures { get; set; }

    public InvalidRequestException(string message, List<ValidationFailure> failures) : base(message)
    {
        Failures = failures ?? throw new ArgumentNullException(nameof(failures), "Validation failures cannot be null");
    }
}