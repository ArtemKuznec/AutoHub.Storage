using AutoHub.Storage.FS;
using AutoHub.Storage.FS.Services;
using AutoHub.Storage.WebApi.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AutoHub.Storage.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PhotosController : ControllerBase
    {
        private readonly IPhotoService _photoService;
        private readonly IWebHostEnvironment _environment;

        public PhotosController(IPhotoService photoService, IWebHostEnvironment environment)
        {
            _photoService = photoService;
            _environment = environment;
        }

        [Authorize]
        [HttpPost("upload/{carAdId}")]
        public async Task<ActionResult<IEnumerable<PhotoInfoResponse>>> UploadPhotos(
            string carAdId,
            List<IFormFile> files)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var fileDataList = new List<FileData>();
            foreach (var file in files)
            {
                var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                memoryStream.Position = 0;

                fileDataList.Add(new FileData
                {
                    Content = memoryStream.ToArray(),
                    FileName = file.FileName,
                    FileSize = file.Length,
                    ContentType = file.ContentType
                });
            }

            var photos = await _photoService.UploadPhotosAsync(
                carAdId,
                fileDataList);

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var response = photos.Select(p => new PhotoInfoResponse
            {
                Id = p.Id,
                FileName = p.FileName,
                FileSize = p.FileSize,
                ContentType = p.ContentType,
                UploadedAt = p.UploadedAt,
                Url = $"{baseUrl}/api/photos/{carAdId}/{p.Id}"
            });

            return Ok(response);
        }

        [HttpGet("{carAdId}")]
        public async Task<ActionResult<IEnumerable<PhotoInfoResponse>>> GetPhotosByFolderAsync(
            string carAdId,
            string name)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var photos = await _photoService.GetPhotosByAdFolderAsync(carAdId);

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var response = photos.Select(p => new PhotoDataResponse
            {
                FileName = p.FileName,
                Content = p.Content,
                FileSize = p.FileSize,
                ContentType = p.ContentType,
                Url = $"{baseUrl}/api/photos/{carAdId}/{p.FileName}"
            });

            return Ok(response);
        }

        [HttpGet("{carAdId}/{photoId}")]
        public async Task<ActionResult<IEnumerable<PhotoDataResponse>>> GetPhotoByIdAsync(
           string carAdId,
           string photoId)
        {
            var photo = await _photoService.GetPhotoByAdIdAsync(carAdId, photoId);

            return File(photo.Content, photo.ContentType, photo.FileName);

        }

    }
}
