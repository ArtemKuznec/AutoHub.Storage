namespace AutoHub.Storage.FS
{
    public class PhotoInfo
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string ContentType { get; set; }
        public DateTime UploadedAt { get; set; }
        public string RelativePath { get; set; }
    }
}
