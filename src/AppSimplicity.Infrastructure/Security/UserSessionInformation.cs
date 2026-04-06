namespace Infrastructure.Security;

public class UserSessionInformation
{
    public bool IsAuthenticated { get; set; }

    public string Identity { get; set; }

    public string FullName { get; set; }

    public string SessionId { get; set; }

    public int UserId { get; set; }

    public string ApplicationId { get; set; }

    public UserSessionInformation()
    {
        this.UserId = 0;
        this.IsAuthenticated = false;
        this.FullName = "unknown";
        this.Identity = "unauthenticated";
        this.SessionId = null;
        this.ApplicationId = null;
    }
}