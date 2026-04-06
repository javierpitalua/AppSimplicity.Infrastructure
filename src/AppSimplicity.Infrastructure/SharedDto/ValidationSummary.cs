namespace Infrastructure.SharedDto
{
    public class ErrorDescription
    {
        public string ErrorCode { get; set; }
        public string Description { get; set; }

        public ErrorDescription(string errorCode, string description)
        {
            this.ErrorCode = errorCode;
            this.Description = description;
        }
    }

    public class ErrorDetail
    {
        public string PropertyName { get; set; }

        public List<ErrorDescription> Errors { get; set; }

        public ErrorDetail()
        {
            this.Errors = new List<ErrorDescription>();
        }
    }

    public class ValidationSummary
    {
        public string ErrorMessage { get; set; }

        public List<ErrorDetail> ErrorDetails { get; set; } = new List<ErrorDetail>();
    }
}
