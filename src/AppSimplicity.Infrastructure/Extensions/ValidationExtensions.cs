using FluentValidation.Results;
using Infrastructure.SharedDto;

namespace Infrastructure.Extensions;

public static class ValidationExtensions
{
    public static CommandResult MapToCommandResult(this InvalidRequestException invalidRequest)
    {
        return new CommandResult
        {
            Ok = false,
            ValidationSummary = invalidRequest.Failures.MapToSummary()
        };
    }

    public static ValidationSummary MapToSummary(this List<ValidationFailure> failures)
    {

        var summary = new ValidationSummary();
        var properties =
                    (from p in failures select p.PropertyName).Distinct().ToList();

        foreach (var propertyName in properties)
        {
            var errorsForProperty =
                        failures.Where(f => f.PropertyName == propertyName)
                        .Select(f => f.ErrorCode)
                        .ToList();

            summary.ErrorDetails.Add(new ErrorDetail
            {
                PropertyName = propertyName,
                Errors = (from p in errorsForProperty
                          select new ErrorDescription("101", p)).ToList()
            });
        }

        return summary;
    }

    public static ValidationSummary MapToSummary(this ValidationResult result)
    {
        var propertyNames = result.Errors.Select(x => x.PropertyName).Distinct();
        var summary = new ValidationSummary()
        {
            ErrorMessage = "Invalid Request"
        };

        summary.ErrorDetails = new List<ErrorDetail>();

        foreach (var propertyName in propertyNames)
        {
            summary.ErrorDetails.Add(new ErrorDetail()
            {
                PropertyName = propertyName,
                Errors = (from p in result.Errors
                          where p.PropertyName == propertyName
                          select new ErrorDescription(p.ErrorCode, p.ErrorMessage)).ToList()
            });
        }

        return summary;
    }
}