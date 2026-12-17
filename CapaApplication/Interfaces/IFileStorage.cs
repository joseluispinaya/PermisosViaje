namespace CapaApplication.Interfaces;

public interface IFileStorage
{
    Task<string?> UploadStreamAsync(Stream stream, string fileName, string folder);
    Task<string?> UploadBase64Async(string base64Image, string fileName, string folder);
}
