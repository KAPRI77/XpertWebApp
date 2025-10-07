namespace XPertWebApp.Models;

public class VideoFile : BaseModel
{
    public int Id { get; set; }
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public long? ByteLength { get; set; }
    public byte[]? VideoData { get; set; }
}
