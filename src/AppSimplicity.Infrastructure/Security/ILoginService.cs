namespace Infrastructure.Security;

public interface ILoginWithPasswordService
{
    public Task<LoginResponse> Login(string userName, string password, CancellationToken ct);
}

public class LoginResponse
{
    public bool IsValid { get; set; }

    public string ErrorMessage { get; set; }
    public string Token { get; set; }
    public DateTime Expiration { get; set; }

    public LoginResponse()
    {
    }

    public LoginResponse(string errorMessage)
    {
        this.IsValid = false;
        this.ErrorMessage = errorMessage;
    }
}