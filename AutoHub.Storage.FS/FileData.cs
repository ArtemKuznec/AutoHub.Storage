namespace AutoHub.Storage.FS
{
    public class FileData
    {
        public byte[] Content { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string ContentType { get; set; }
    }
}
