namespace AutoHub.Storage.WebApi.Contracts
{
    public record PhotoDataResponse : PhotoInfoResponse
    {
        public byte[] Content { get; set; }

    }
}
