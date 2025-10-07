namespace XPertWebApp.Models;

public class ActivityLog : BaseModel
{
    public long Id { get; set; }
    public int UserId { get; set; }
    public required string Action { get; set; }
    public required string Host { get; set; }
    public string? Path { get; set; }
    public string? QueryString { get; set; }
    public string? IPAddress { get; set; }
    public string? UserAgent { get; set; }
}
