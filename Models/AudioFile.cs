namespace XPertWebApp.Models;

public class AudioFile : BaseModel
{
    public int Id { get; set; }
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public long? ByteLength { get; set; }
    public byte[]? AudioData { get; set; }
}
