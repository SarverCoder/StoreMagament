using Microsoft.AspNetCore.Http;
using StoreManagement.Domain.Entities;

namespace StoreManagement.Application.Services;

public interface IImageService
{
    public Task<Image> UploadImageAsync(IFormFile file);
    public Task<IEnumerable<Image>> UploadImagesAsync(IEnumerable<IFormFile> files);
    public Task<bool> DeleteImageAsync(long imageId);
    public Task<string> UploadLogoAsync(IFormFile file);
    public Task<bool> DeleteLogoAsync(string logo);
    Task<string> UploadAdminPhotoAsync(IFormFile file);
    Task<bool> DeleteAdminPhoto(string photo);
}