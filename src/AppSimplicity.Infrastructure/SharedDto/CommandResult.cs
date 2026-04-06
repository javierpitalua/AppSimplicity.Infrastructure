namespace Infrastructure.SharedDto
{
    public class CommandResult
    {
        public bool Ok { get; set; }

        public string OperationId { get; set; }

        public ValidationSummary ValidationSummary { get; set; }
    }
}