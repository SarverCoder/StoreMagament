using Microsoft.AspNetCore.Http;

namespace StoreManagement.Application.Models.Images;

public class ImageCreateDto
{
    public IFormFile File { get; set; }
}