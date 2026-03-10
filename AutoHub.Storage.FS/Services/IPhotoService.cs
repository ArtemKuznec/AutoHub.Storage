namespace AutoHub.Storage.FS.Services
{
    public interface IPhotoService
    {
        Task<IEnumerable<PhotoInfo>> UploadPhotosAsync(string carAdId, IEnumerable<FileData> files, CancellationToken ct = default);
        Task<IEnumerable<FileData>> GetPhotosByAdFolderAsync(string carAdId, CancellationToken ct = default);
        Task<FileData> GetPhotoByAdIdAsync(string carAdId, string photoId, CancellationToken ct = default);
    }

}
