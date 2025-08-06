namespace NotificationModule.Channels.Email;

public class EmailSmtpSettings
{
    public string FromName { get; set; } = "Laness";
    public string FromEmail { get; set; } = "";
    public string SmtpServer { get; set; } = "";
    public short Port { get; set; } = 587;
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
