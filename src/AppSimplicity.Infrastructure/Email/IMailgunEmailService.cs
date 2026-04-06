namespace Infrastructure.Email;

public interface IMailgunEmailService
{
    void Send(RequestEmail email);
}
