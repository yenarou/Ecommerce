namespace ECommerce.Infrastructure.Notifications;

public class SendGridOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string FromEmail { get; set; } = string.Empty;
    public string FromName { get; set; } = "Hilo y Alma";
    public string BaseUrl { get; set; } = "https://api.sendgrid.com";
}