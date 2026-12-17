using ConcertBooking.WebApp.Application.Contracts.Infrastructure.ImageUrl;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace ConcertBooking.WebApp.Infrastructure.ImageUrl;

public class UtilityService(
    IWebHostEnvironment environment,
    IHttpContextAccessor contextAccessor)
    : IUtilityService
{
    ///<inheritdoc/>
    public async Task<string> SaveImage(string containerName, Stream fileStream, string fileName)
    {
        var extension = Path.GetExtension(fileName);
        var uniqueFileName = $"{Guid.CreateVersion7()}{extension}";
        var folder = Path.Combine(environment.WebRootPath, containerName);

        if(!Directory.Exists(folder))
        {
            Directory.CreateDirectory(folder);
        }

        var filePath = Path.Combine(folder, uniqueFileName);

        // Directly copy the stream to the file path (more efficient than using a MemoryStream)
        await using(var outputFileStream = new FileStream(filePath, FileMode.Create))
        {
            await fileStream.CopyToAsync(outputFileStream);
        }

        HttpRequest request = contextAccessor.HttpContext!.Request;
        return $"{request.Scheme}://{request.Host}/{containerName}/{uniqueFileName}";
    }

    ///<inheritdoc/>
    public async Task<string> EditImage(string containerName, Stream fileStream, string fileName, string dbPath)
    {
        await DeleteImage(containerName, dbPath);
        return await SaveImage(containerName, fileStream, fileName);
    }

    ///<inheritdoc/>
    public Task DeleteImage(string containerName, string dbPath)
    {
        if(string.IsNullOrEmpty(dbPath))
        {
            return Task.CompletedTask;
        }
        var fileName = Path.GetFileName(dbPath);
        var completePath = Path.Combine(environment.WebRootPath, containerName, fileName);

        if(File.Exists(completePath))
        {
            File.Delete(completePath);
        }
        return Task.CompletedTask;
    }
}
