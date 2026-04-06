namespace Infrastructure.Email;

public class RequestEmail
{
    public string From { get; set; }
    public string To { get; set; }
    public string Subject { get; set; }
    public string Text { get; set; }
    public string HtmlContent { get; set; }
}
