namespace Infrastructure.Security;



public interface IUserSessionProvider
{
    UserSessionInformation CurrentUser { get; }
}