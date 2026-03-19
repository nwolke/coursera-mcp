using Microsoft.Extensions.Options;
using Microsoft.Playwright;

namespace CourseraMcp.Services;

public class PlaywrightService(IOptions<CourseraOptions> options)
{
    private readonly CourseraOptions _options = options.Value;

    public bool HasSavedSession =>
        File.Exists(_options.ResolvedSessionFile);

    public async Task<List<CourseProgress>> ScrapeProgressAsync()
    {
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new()
        {
            Headless = false // visible on first login run
        });

        var contextOptions = new BrowserNewContextOptions();
        if (HasSavedSession)
        {
            contextOptions.StorageStatePath = _options.ResolvedSessionFile;
        }

        await using var context = await browser.NewContextAsync(contextOptions);
        var page = await context.NewPageAsync();

        await page.GotoAsync("https://www.coursera.org/my-learning");

        if (!HasSavedSession)
        {
            // Pause here so the user can log in manually
            Console.Error.WriteLine(
                "No saved session found. Please log in to Coursera in the browser window, then press Enter here.");
            Console.ReadLine();

            // Save session for next time
            EnsureDirectoryExists(_options.ResolvedSessionFile);
            await context.StorageStateAsync(new()
            {
                Path = _options.ResolvedSessionFile
            });
        }

        // TODO: implement scraping logic once we inspect the DOM
        var results = new List<CourseProgress>();
        return results;
    }

    private static void EnsureDirectoryExists(string filePath)
    {
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
    }
}

public record CourseProgress(string Title, string Url, int PercentComplete);
