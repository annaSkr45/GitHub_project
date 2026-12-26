namespace ProductManagement.API.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _folder;

    public FileStorageService(IWebHostEnvironment env)
    {
        _folder = Path.Combine(env.ContentRootPath, "Uploads");
        Directory.CreateDirectory(_folder);
    }

    public string GetPath(string fileName) => Path.Combine(_folder, fileName);

    public void Delete(string fileName) => File.Delete(GetPath(fileName));

    public async Task<string> SaveAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{extension}";

        await using var stream = File.Create(GetPath(fileName));
        await file.CopyToAsync(stream);

        return fileName;
    }
}