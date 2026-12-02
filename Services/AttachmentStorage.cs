using System.Text.RegularExpressions;

namespace TodoAttachmentTask.Services;

public class AttachmentStorage(IWebHostEnvironment environment)
{
    public const long MaximumBytes = 10 * 1024 * 1024;
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        { ".pdf", ".txt", ".png", ".jpg", ".jpeg", ".docx", ".xlsx" };
    private readonly string directory = Path.Combine(environment.ContentRootPath, "App_Data", "attachments");

    public async Task<(string storedName, string originalName)> SaveAsync(IFormFile file, CancellationToken cancellationToken)
    {
        var originalName = Path.GetFileName(file.FileName);
        var extension = Path.GetExtension(originalName);
        if (file.Length == 0 || file.Length > MaximumBytes)
            throw new InvalidDataException("Choose a file between 1 byte and 10 MB.");
        if (!AllowedExtensions.Contains(extension) || string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(originalName)))
            throw new InvalidDataException("Allowed file types: PDF, TXT, PNG, JPG, DOCX, XLSX.");
        originalName = Regex.Replace(originalName, @"[\p{C}]", "").Trim();
        if (originalName.Length > 255) throw new InvalidDataException("The file name is too long.");

        Directory.CreateDirectory(directory);
        var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var path = Path.Combine(directory, storedName);
        await using var destination = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        try { await file.CopyToAsync(destination, cancellationToken); }
        catch { destination.Close(); File.Delete(path); throw; }
        return (storedName, originalName);
    }

    public string? GetPath(string? storedName)
    {
        if (string.IsNullOrWhiteSpace(storedName) || Path.GetFileName(storedName) != storedName)
            return null;
        return Path.Combine(directory, storedName);
    }

    public void Delete(string? storedName)
    {
        var path = GetPath(storedName);
        if (path is not null && File.Exists(path)) File.Delete(path);
    }
}
