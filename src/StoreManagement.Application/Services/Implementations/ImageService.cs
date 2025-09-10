using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Exceptions;

namespace StoreManagement.Application.Services.Implementations;

public class ImageService : IImageService
{
    private readonly DatabaseContext _context;

    public ImageService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<Image> UploadImageAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ValidationException("Invalid image file.");

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Path.GetRandomFileName()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        var image = new Image
        {
            ImageName = fileName,
            ImageUrl = $"/images/{fileName}"
        };


        await _context.Images.AddAsync(image);

        return image;

    }

    public async Task<IEnumerable<Image>> UploadImagesAsync(IEnumerable<IFormFile> files)
    {
        var uploadedImages = new List<Image>();

        foreach (var file in files)
        {
            var image = await UploadImageAsync(file);
            uploadedImages.Add(image);
        }

        return uploadedImages;
    }

    public async Task<bool> DeleteImageAsync(long imageId)
    {
        var image = await _context.Images.FirstOrDefaultAsync(x => x.Id == imageId);
        if (image == null)
            throw new NotFoundException( "Image not found.");

        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", image.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        _context.Remove(imageId);

        return true;
    }

    public async Task<string> UploadLogoAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ValidationException("Invalid image file.");

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "logos");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Path.GetRandomFileName()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/logos/{fileName}";

    }

    public Task<bool> DeleteLogoAsync(string logo)
    {
        if (string.IsNullOrWhiteSpace(logo))
            throw new ValidationException("Logo path is invalid.");

        // "/logos/file.png" ni toza pathga aylantiramiz
        var filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            logo.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
        );

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            return Task.FromResult(true);
        }

        return Task.FromResult(false); // agar fayl topilmasa
    }

    public async Task<string> UploadAdminPhotoAsync(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ValidationException("Invalid image file.");

        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "photos");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);


        var fileName = $"{Path.GetRandomFileName()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/photos/{fileName}";


    }

    public Task<bool> DeleteAdminPhoto(string photo)
    {

        if (string.IsNullOrWhiteSpace(photo))
            throw new ValidationException("Logo path is invalid.");

        var filePath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot",
            photo.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
        );

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            return Task.FromResult(true);
        }

        return Task.FromResult(false); // agar fayl topilmasa
    }
}