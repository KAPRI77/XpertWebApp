namespace XPertWebApp.Models;

public class ImageFile : BaseModel
{
    public int Id { get; set; }
    public string? FileName { get; set; }
    public string? ContentType { get; set; }
    public long? ByteLength { get; set; }
    public byte[]? ImageData { get; set; }
}
