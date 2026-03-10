using Microsoft.Extensions.Options;

namespace AutoHub.Storage.FS.Services
{
    public class PhotoService : IPhotoService
    {
        private readonly string _storagePath;
        private readonly PhotoValidationSettings _validationSettings;

        public PhotoService(IOptions<StorageSettings> settings)
        {
            _storagePath = settings.Value.StoragePath;
            _validationSettings = new PhotoValidationSettings
            {
                MaxFileSizeMB = settings.Value.MaxFileSizeMB,
                AllowedExtensions = settings.Value.AllowedExtensions
            };
        }

        public async Task<IEnumerable<PhotoInfo>> UploadPhotosAsync(
            string carAdId, 
            IEnumerable<FileData> files, 
            CancellationToken ct = default)
        {
            var photos = new List<PhotoInfo>();
            var carAdPath = Path.Combine(_storagePath, carAdId);

            if (!Directory.Exists(carAdPath))
                Directory.CreateDirectory(carAdPath);

            foreach (var file in files)
            {
                ValidateFile(file);

                var photoId = Guid.NewGuid();
                var fileExtension = Path.GetExtension(file.FileName);
                var fileName = $"{photoId}{fileExtension}";
                var filePath = Path.Combine(carAdPath, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    using (var memoryStream = new MemoryStream(file.Content))
                    {
                        await memoryStream.CopyToAsync(fileStream);
                    }
                }

                var photoInfo = new PhotoInfo
                {
                    Id = photoId,
                    FileName = file.FileName,
                    FileSize = file.FileSize,
                    ContentType = file.ContentType,
                    UploadedAt = DateTime.UtcNow,
                    RelativePath = Path.Combine(carAdId.ToString(), fileName)
                };

                photos.Add(photoInfo);
            }

            return photos;
        }

        public async Task<IEnumerable<FileData>> GetPhotosByAdFolderAsync(string carAdId, CancellationToken ct = default)
        {
            var photos = new List<FileData>();
            var carAdPath = Path.Combine(_storagePath, carAdId);

            if (!Directory.Exists(carAdPath))
            {
                return photos;
            }

            var files = Directory.GetFiles(carAdPath);

            foreach (var filePath in files)
            {
                try
                {
                    var fileInfo = new FileInfo(filePath);

                    byte[] fileContent = await System.IO.File.ReadAllBytesAsync(filePath);

                    string contentType = GetContentType(fileInfo.Extension);

                    photos.Add(new FileData
                    {
                        Content = fileContent,
                        FileName = fileInfo.Name,
                        FileSize = fileInfo.Length,
                        ContentType = contentType
                    });
                }
                catch (Exception ex)
                {
                    //_logger.LogError(ex, $"Ошибка при чтении файла {filePath}");
                    throw;
                }
            }

            return photos;
        }

        public async Task<FileData> GetPhotoByAdIdAsync(string carAdId, string photoId, CancellationToken ct = default)
        {
            var carAdPath = Path.Combine(_storagePath, carAdId);
            var photoPath = Path.Combine(_storagePath, carAdId, photoId);

            if (!Directory.Exists(carAdPath))
            {
                return null;
            }

            var files = Directory.GetFiles(carAdPath);

            foreach ( var filePath in files)
            {
                if (Path.GetFileName(filePath).Contains(photoId))
                {
                    try
                    {
                        var fileInfo = new FileInfo(filePath);

                        byte[] fileContent = await System.IO.File.ReadAllBytesAsync(filePath);

                        string contentType = GetContentType(fileInfo.Extension);

                        return new FileData
                        {
                            Content = fileContent,
                            FileName = fileInfo.Name,
                            FileSize = fileInfo.Length,
                            ContentType = contentType
                        };
                    }
                    catch (Exception ex)
                    {
                        //_logger.LogError(ex, $"Ошибка при чтении файла {filePath}");
                        throw;
                    }
                }
            }

            return null;
            
        }

        private string GetContentType(string extension)
        {
            return extension.ToLower() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".gif" => "image/gif",
                ".bmp" => "image/bmp",
                ".webp" => "image/webp",
                ".svg" => "image/svg+xml",
                ".ico" => "image/x-icon",
                ".tiff" or ".tif" => "image/tiff",
                _ => "application/octet-stream"
            };
        }
        private void ValidateFile(FileData file)
        {
            if (file.FileSize > _validationSettings.MaxFileSizeMB * 1024 * 1024)
                throw new InvalidOperationException($"File size exceeds {_validationSettings.MaxFileSizeMB}MB");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_validationSettings.AllowedExtensions.Contains(extension))
                throw new InvalidOperationException($"File extension {extension} is not allowed");
        }
    }

    public class PhotoValidationSettings
    {
        public int MaxFileSizeMB { get; set; }
        public string[] AllowedExtensions { get; set; }
    }
}
