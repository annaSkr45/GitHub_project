namespace ProductManagement.API.Services;

public class ImageValidator
{
    private const long MaxSize = 2 * 1024 * 1024; //2 MB
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47];

    public static string? Validate(IFormFile file)
    {

        if (file.Length == 0) return "File is empty";
        if (file.Length > MaxSize) return "Max size is 2 MB";

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var signature = extension switch
        {
            ".jpg" or ".jpeg" => Jpeg,
            ".png" => Png,
            _ => null
        };

        if (signature is null) return "Only .jpg .jpeg .png";

        var header = new byte[signature.Length];
        using var stream = file.OpenReadStream();
        var read = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);

        if (read < header.Length || !header.SequenceEqual(signature))
            return "Content does not match the extension";

        return null;

    }
}