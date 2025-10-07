namespace XPertWebApp.Utility;

public class SmtpConfiguration
{
    public string Host { get; set; }
    public int Port { get; set; }
    public string FromEmailId { get; set; }
    public string Pass { get; set; }
    public string CCEmailId { get; set; }
}

public class NotificationConfiguration
{
    public SmtpConfiguration SMTP { get; set; }
    public bool SendMail { get; set; }
    public string? SiteUrl { get; set; }
}
