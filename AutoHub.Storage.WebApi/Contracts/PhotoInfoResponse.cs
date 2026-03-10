namespace AutoHub.Storage.WebApi.Contracts
{
    public record PhotoInfoResponse
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public string ContentType { get; set; }
        public DateTime UploadedAt { get; set; }
        public string Url { get; set; }
    }
}
