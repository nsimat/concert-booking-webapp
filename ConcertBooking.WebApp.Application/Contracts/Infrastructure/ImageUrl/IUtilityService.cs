using Microsoft.AspNetCore.Http;

namespace ConcertBooking.WebApp.Application.Contracts.Infrastructure.ImageUrl;

/// <summary>
/// Interface that provides operations for saving, updating, and deleting image resources in a specified storage container.
/// </summary>
public interface IUtilityService
{
    /// <summary>
    /// Saves an image stream to the specified container using the provided file name.
    /// </summary>
    /// <param name="containerName">The name of the storage container where the image will be saved.</param>
    /// <param name="fileStream">The stream containing the image data to save.</param>
    /// <param name="fileName">The file name to assign to the saved image.</param>
    /// <returns>A task that represents the asynchronous save operation. The task result contains the stored image path or URL.</returns>
    Task<string> SaveImage(string containerName, Stream fileStream, string  fileName);

    /// <summary>
    /// Updates an existing image by replacing it with the supplied image stream and file name.
    /// </summary>
    /// <param name="containerName">The name of the storage container where the image is stored.</param>
    /// <param name="fileStream">The stream containing the replacement image data.</param>
    /// <param name="fileName">The file name to assign to the updated image.</param>
    /// <param name="dbPath">The existing stored image path or URL to replace.</param>
    /// <returns>A task that represents the asynchronous update operation. The task result contains the updated image path or URL.</returns>
    Task<string> EditImage(string containerName, Stream fileStream, string fileName, string dbPath);

    /// <summary>
    /// Deletes an image from the specified container using its stored path or URL.
    /// </summary>
    /// <param name="containerName">The name of the storage container where the image is stored.</param>
    /// <param name="dbPath">The stored image path or URL identifying the image to delete.</param>
    /// <returns>A task that represents the asynchronous delete operation.</returns>
    Task DeleteImage(string containerName, string dbPath);
}
