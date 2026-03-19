using System.Text.Json;
using Microsoft.Extensions.Options;

namespace CourseraMcp.Services;

public class ProgressFileService(IOptions<CourseraOptions> options)
{
    private readonly CourseraOptions _options = options.Value;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public async Task SaveAsync(List<CourseProgress> progress)
    {
        var path = _options.ResolvedProgressFile;
        EnsureDirectoryExists(path);

        var payload = new ProgressSnapshot
        {
            CapturedAt = DateTimeOffset.UtcNow,
            Courses = progress
        };

        await File.WriteAllTextAsync(
            path,
            JsonSerializer.Serialize(payload, JsonOptions));
    }

    public async Task<ProgressSnapshot?> LoadAsync()
    {
        var path = _options.ResolvedProgressFile;
        if (!File.Exists(path)) return null;

        var json = await File.ReadAllTextAsync(path);
        return JsonSerializer.Deserialize<ProgressSnapshot>(json);
    }

    private static void EnsureDirectoryExists(string filePath)
    {
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
    }
}

public record ProgressSnapshot
{
    public DateTimeOffset CapturedAt { get; init; }
    public List<CourseProgress> Courses { get; init; } = [];
}
