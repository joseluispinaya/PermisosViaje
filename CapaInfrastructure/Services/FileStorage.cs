using CapaApplication.Interfaces;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;
using System.Net;

namespace CapaInfrastructure.Services;

public class FileStorage : IFileStorage
{
    private const int MaxFileSizeBytes = 2 * 1024 * 1024; // 2 MB
    private readonly Cloudinary? _cloudinary;

    public FileStorage(IConfiguration configuration)
    {
        var cloudName = configuration["CloudinarySettings:CloudName"];
        var apiKey = configuration["CloudinarySettings:ApiKey"];
        var apiSecret = configuration["CloudinarySettings:ApiSecret"];

        if (!string.IsNullOrWhiteSpace(cloudName) &&
            !string.IsNullOrWhiteSpace(apiKey) &&
            !string.IsNullOrWhiteSpace(apiSecret))
        {
            var account = new Account(cloudName, apiKey, apiSecret);
            _cloudinary = new Cloudinary(account)
            {
                Api = { Secure = true }
            };
        }
    }

    public async Task<string?> UploadStreamAsync(Stream stream, string fileName, string folder)
    {
        if (_cloudinary is null || stream is null || stream.Length == 0)
            return null;

        try
        {
            if (stream.CanSeek)
                stream.Position = 0;

            var carpetaLimpia = (folder ?? "general").Trim().Trim('/');
            var nombreBase = string.IsNullOrWhiteSpace(fileName)
                ? $"foto_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}"
                : Path.GetFileNameWithoutExtension(fileName);

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(fileName ?? $"{nombreBase}.jpg", stream),
                Folder = $"DnaRiberalta/{carpetaLimpia}",
                PublicId = nombreBase,
                Overwrite = true,
                Transformation = new Transformation()
                    .Width(640)
                    .Crop("limit")
                    .Quality("auto:good")
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult is not null &&
                uploadResult.StatusCode == HttpStatusCode.OK &&
                uploadResult.Error is null &&
                uploadResult.SecureUrl is not null)
            {
                return uploadResult.SecureUrl.AbsoluteUri;
            }

            Debug.WriteLine($"Cloudinary error: {uploadResult?.Error?.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error en FileStorage.UploadStreamAsync: {ex.Message}");
            return null;
        }
    }

    public async Task<string?> UploadBase64Async(string base64Image, string fileName, string folder)
    {
        if (string.IsNullOrWhiteSpace(base64Image))
            return null;

        try
        {
            var base64Limpio = base64Image.Contains(',')
                ? base64Image[(base64Image.IndexOf(',') + 1)..]
                : base64Image;

            var imageBytes = Convert.FromBase64String(base64Limpio);

            if (imageBytes.Length == 0 || imageBytes.Length > MaxFileSizeBytes)
            {
                Debug.WriteLine("Imagen Base64 vacía o supera el límite de 2 MB.");
                return null;
            }

            using var ms = new MemoryStream(imageBytes);
            return await UploadStreamAsync(ms, fileName, folder);
        }
        catch (FormatException ex)
        {
            Debug.WriteLine($"Formato Base64 inválido: {ex.Message}");
            return null;
        }
    }
}
